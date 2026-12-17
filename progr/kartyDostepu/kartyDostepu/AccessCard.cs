
using System;

namespace RejestracjaKart
{
    public class AccessCard
    {
        public string FullName { get; set; }
        public string Role { get; set; }
        public int Days { get; set; }
        public bool HasAdminRights { get; set; }
        public bool HasLabNetwork { get; set; }
        public string AccessCode { get; private set; }

        public AccessCard(
            string fullName,
            string role,
            int days,
            bool admin,
            bool network)
        {
            FullName = fullName;
            Role = role;
            Days = days;
            HasAdminRights = admin;
            HasLabNetwork = network;

            AccessCode = GenerateAccessCode(fullName);
        }

        private string GenerateAccessCode(string name)
        {
            string[] words = name.Trim().Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            string first = words[0].ToUpper();
            string last = words.Length > 1
                ? words[1].ToUpper()
                : "";

            string codePart =
                GetTwoLetters(first) +
                GetTwoLetters(last);

            Random random = new Random();

            int number = random.Next(1000, 10000);

            return codePart + "-" + number;
        }

        private string GetTwoLetters(string word)
        {
            if (word.Length >= 2)
                return word.Substring(0, 2);

            if (word.Length == 1)
                return word + "X";

            return "XX";
        }

        public override string ToString()
        {
            return $"[{AccessCode}] {FullName} — {Role} ({Days} dni)";
        }
    }
}
