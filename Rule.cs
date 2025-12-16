using System.Collections.Generic;

namespace lab_IS_c_
{
    public class Rule
    {
        public string Id { get; set; }
        public List<string> Premises { get; set; }
        public string Conclusion { get; set; }
        public string Description { get; set; }
        public double Confidence { get; set; }

        public Rule(string id, List<string> premises, string conclusion, string description, double confidence = 1.0)
        {
            Id = id;
            Premises = premises;
            Conclusion = conclusion;
            Description = description;
            Confidence = confidence;
        }

        public override string ToString()
        {
            return $"{Id}: ЕСЛИ {string.Join(" И ", Premises)} ТО {Conclusion} (Уверенность: {Confidence:F2})";
        }
    }
}