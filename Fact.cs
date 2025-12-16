using System;

namespace lab_IS_c_
{
    public class Fact
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public double Confidence { get; set; }
        public int Level { get; set; }
        public bool IsDerived { get; set; }
        public Rule DerivedBy { get; set; }

        public Fact(string id, string description, double confidence = 1.0, int level = 0, bool isDerived = false)
        {
            Id = id;
            Description = description;
            Confidence = confidence;
            Level = level;
            IsDerived = isDerived;
        }

        public override string ToString()
        {
            return $"{Id}: {Description} (Уверенность: {Confidence:F2})";
        }
    }
}