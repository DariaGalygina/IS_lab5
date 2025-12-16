using System;
using System.Collections.Generic;
using System.Text;

namespace lab_IS_c_.Common
{
    public static class Constants
    {
        public const int MAX_ITERATIONS = 100;
        public const int MAX_DEPTH = 15;
        public const int PAGE_SIZE = 10;
        public const int GOALS_PAGE_SIZE = 15;

        public static class FilePaths
        {
            public const string DEFAULT_FACTS_FILE = "facts.txt";
            public const string DEFAULT_RULES_FILE = "rules.txt";
        }

        public static class MenuOptions
        {
            public const string LOAD_DATA = "1";
            public const string MANAGE_GOALS = "2";
            public const string FORWARD_CHAINING = "3";
            public const string BACKWARD_CHAINING = "4";
            public const string SHOW_ALL_RULES = "5";
            public const string SHOW_ALL_FACTS = "6";
            public const string SHOW_KNOWN_FACTS = "7";
            public const string EXIT = "0";
        }
    }
}