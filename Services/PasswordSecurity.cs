using System;
using System.Security.Cryptography;
using System.Text;

namespace SenAgriculture.Services
{
    public static class PasswordSecurity
    {
        private const int NbIterations = 100_000;
        private const int TailleSel = 16;
        private const int TailleCle = 32;

        /// <summary>
        /// Hache un mot de passe avec PBKDF2-SHA256
        /// Format stocké : PBKDF2$iterations$sel_base64$hash_base64
        /// </summary>
        public static string Hasher(string motDePasse)
        {
            byte[] sel = new byte[TailleSel];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(sel);

            byte[] hash = Deriver(motDePasse, sel, NbIterations, TailleCle);

            return $"PBKDF2${NbIterations}${Convert.ToBase64String(sel)}${Convert.ToBase64String(hash)}";
        }

        /// <summary>
        /// Vérifie un mot de passe contre le hash stocké en DB
        /// Gère les formats : PBKDF2$..., SHA256:..., texte clair (legacy)
        /// </summary>
        public static bool Verifier(string motDePasse, string hashStocke)
        {
            if (string.IsNullOrEmpty(hashStocke)) return false;

            // Format PBKDF2 (nouveau)
            if (hashStocke.StartsWith("PBKDF2$"))
            {
                var parties = hashStocke.Split('$');
                if (parties.Length != 4) return false;

                int iterations = int.Parse(parties[1]);
                byte[] sel = Convert.FromBase64String(parties[2]);
                byte[] hashAttendu = Convert.FromBase64String(parties[3]);

                byte[] hashCalcule = Deriver(motDePasse, sel, iterations, hashAttendu.Length);
                return Compareraison(hashCalcule, hashAttendu);
            }

            // Format SHA256 (legacy)
            if (hashStocke.StartsWith("SHA256:"))
            {
                string hash = hashStocke.Substring(7);
                string hashMdp = HashSHA256(motDePasse);
                return hash == hashMdp;
            }

            // Texte clair (très ancien, fallback)
            return motDePasse == hashStocke;
        }

        /// <summary>
        /// Vérifie si le hash est ancien et doit être migré vers PBKDF2
        /// </summary>
        public static bool NecessiteMigration(string hashStocke)
        {
            return !string.IsNullOrEmpty(hashStocke) && !hashStocke.StartsWith("PBKDF2$");
        }

        /// <summary>
        /// Valide la politique de mot de passe
        /// Retourne (valide, messageErreur)
        /// </summary>
        public static (bool valide, string message) Valider(string motDePasse, string identifiant)
        {
            if (string.IsNullOrEmpty(motDePasse))
                return (false, "Le mot de passe est obligatoire.");

            if (motDePasse.Length < 8)
                return (false, "Le mot de passe doit contenir au moins 8 caractères.");

            if (motDePasse.Contains(" "))
                return (false, "Le mot de passe ne doit pas contenir d'espace.");

            if (motDePasse.Equals(identifiant, StringComparison.OrdinalIgnoreCase))
                return (false, "Le mot de passe ne peut pas être identique à l'identifiant.");

            bool aMajuscule = false, aMinuscule = false, aChiffre = false, aSpecial = false;
            string speciaux = "!@#$%^&*()_+-=[]{}|;':\",./<>?";

            foreach (char c in motDePasse)
            {
                if (char.IsUpper(c)) aMajuscule = true;
                else if (char.IsLower(c)) aMinuscule = true;
                else if (char.IsDigit(c)) aChiffre = true;
                else if (speciaux.Contains(c.ToString())) aSpecial = true;
            }

            if (!aMajuscule) return (false, "Le mot de passe doit contenir au moins 1 majuscule.");
            if (!aMinuscule) return (false, "Le mot de passe doit contenir au moins 1 minuscule.");
            if (!aChiffre) return (false, "Le mot de passe doit contenir au moins 1 chiffre.");
            if (!aSpecial) return (false, "Le mot de passe doit contenir au moins 1 caractère spécial (!@#$%...).");

            return (true, "");
        }

        /// <summary>
        /// Génère un mot de passe temporaire aléatoire de 10 caractères
        /// </summary>
        public static string GenererMotDePasseTemporaire()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789!@#$";
            var random = new Random();
            char[] mdp = new char[10];
            mdp[0] = "ABCDEFGHJKLMNPQRSTUVWXYZ"[random.Next(24)];
            mdp[1] = "abcdefghjkmnpqrstuvwxyz"[random.Next(23)];
            mdp[2] = "23456789"[random.Next(8)];
            mdp[3] = "!@#$"[random.Next(4)];
            for (int i = 4; i < 10; i++)
                mdp[i] = chars[random.Next(chars.Length)];
            // Mélanger
            for (int i = mdp.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                char tmp = mdp[i]; mdp[i] = mdp[j]; mdp[j] = tmp;
            }
            return new string(mdp);
        }

        // ─── Méthodes privées ─────────────────────────────────────────────

        private static byte[] Deriver(string motDePasse, byte[] sel, int iterations, int taille)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(motDePasse, sel, iterations,
                HashAlgorithmName.SHA256))
                return pbkdf2.GetBytes(taille);
        }

        private static bool Compareraison(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        private static string HashSHA256(string input)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}
