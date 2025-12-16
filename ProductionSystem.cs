using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace lab_IS_c_
{
    public class ProductionSystem
    {
        public Dictionary<string, Fact> Facts { get; private set; }
        public List<Rule> Rules { get; private set; }
        private List<string> knownFacts;
        private List<string> executionTrace;
        private Dictionary<string, BackwardNode> proofTreeCache; 
        private Dictionary<BackwardNode, bool> provenCache; 
        private HashSet<BackwardNode> printedNodes; 

        public ProductionSystem()
        {
            Facts = new Dictionary<string, Fact>();
            Rules = new List<Rule>();
            knownFacts = new List<string>();
            executionTrace = new List<string>();
            proofTreeCache = new Dictionary<string, BackwardNode>();
            provenCache = new Dictionary<BackwardNode, bool>();
            printedNodes = new HashSet<BackwardNode>();
        }

        public void LoadFacts(string filePath)
        {
            try
            {
                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                        continue;

                    var parts = line.Split(';');
                    if (parts.Length >= 2)
                    {
                        string id = parts[0].Trim();
                        string description = parts[1].Trim();
                        double confidence = 1.0;

                        if (parts.Length >= 3 && double.TryParse(parts[2].Trim(), out double conf))
                            confidence = conf;

                        int level = 0;
                        if (id.StartsWith("f"))
                        {
                            int.TryParse(id.Substring(1), out int num);
                            level = (num - 1) / 25 + 1;
                        }

                        Facts[id] = new Fact(id, description, confidence, level);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки фактов из файла {filePath}: {ex.Message}");
            }
        }

        public void LoadRules(string filePath)
        {
            try
            {
                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                        continue;

                    var parts = line.Split(';');
                    if (parts.Length >= 4)
                    {
                        string id = parts[0].Trim();
                        var premises = parts[1].Trim().Split(' ').Select(p => p.Trim()).ToList();
                        string conclusion = parts[2].Trim();
                        string description = parts[3].Trim();
                        double confidence = 1.0;

                        if (parts.Length >= 5 && double.TryParse(parts[4].Trim(), out double conf))
                            confidence = conf;

                        Rules.Add(new Rule(id, premises, conclusion, description, confidence));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки правил из файла {filePath}: {ex.Message}");
            }
        }

        public void InitializeKnownFacts(List<string> initialFacts)
        {
            knownFacts.Clear();
            executionTrace.Clear();
            ClearCaches();

            foreach (var factId in initialFacts)
            {
                if (Facts.ContainsKey(factId))
                {
                    knownFacts.Add(factId);
                    executionTrace.Add($"Инициализация: добавлен факт {factId} - {Facts[factId].Description}");
                }
            }
        }

        private void ClearCaches()
        {
            proofTreeCache.Clear();
            provenCache.Clear();
            printedNodes.Clear();
        }

        public List<string> ForwardChaining(List<string> goals = null)
        {
            executionTrace.Clear();
            executionTrace.Add("=== НАЧАЛО ПРЯМОГО ВЫВОДА ===");

            bool newFactsDerived;
            int iteration = 0;

            do
            {
                newFactsDerived = false;
                iteration++;
                executionTrace.Add($"\nИтерация {iteration}:");

                var newFactsThisIteration = new List<string>();

                foreach (var rule in Rules)
                {
                    if (CanApplyRule(rule) && !knownFacts.Contains(rule.Conclusion))
                    {
                        ApplyRule(rule, ref newFactsDerived, newFactsThisIteration, goals);
                    }
                }

                executionTrace.Add($"  Новых фактов на итерации: {newFactsThisIteration.Count}");

                if (iteration > 100)
                {
                    executionTrace.Add("ПРЕРВАНО: превышено максимальное количество итераций");
                    break;
                }

            } while (newFactsDerived);

            executionTrace.Add($"\n=== КОНЕЦ ПРЯМОГО ВЫВОДА ===");
            executionTrace.Add($"Всего фактов: {knownFacts.Count}");

            return knownFacts;
        }

        private bool CanApplyRule(Rule rule)
        {
            foreach (var premise in rule.Premises)
            {
                if (!knownFacts.Contains(premise))
                {
                    return false;
                }
            }
            return true;
        }

        private void ApplyRule(Rule rule, ref bool newFactsDerived, List<string> newFactsThisIteration, List<string> goals)
        {
            double minConfidence = rule.Confidence;
            foreach (var premise in rule.Premises)
            {
                if (Facts.ContainsKey(premise))
                    minConfidence = Math.Min(minConfidence, Facts[premise].Confidence);
            }

            if (Facts.ContainsKey(rule.Conclusion))
            {
                Facts[rule.Conclusion].Confidence = Math.Max(Facts[rule.Conclusion].Confidence, minConfidence);
                Facts[rule.Conclusion].IsDerived = true;
                Facts[rule.Conclusion].DerivedBy = rule;
            }

            knownFacts.Add(rule.Conclusion);
            newFactsDerived = true;
            newFactsThisIteration.Add(rule.Conclusion);

            executionTrace.Add($"Применено правило {rule.Id}: {rule.Description}");
            executionTrace.Add($"  Добавлен факт: {rule.Conclusion} - {Facts[rule.Conclusion].Description}");

            if (goals != null && goals.Contains(rule.Conclusion))
            {
                executionTrace.Add($"  ЦЕЛЬ ДОСТИГНУТА: {rule.Conclusion}");
            }
        }

        private bool TryProveFact(string factId, int depth, HashSet<string> visitedFacts, bool useOnlyBasicFacts, out BackwardNode node)
        {
            string cacheKey = $"{factId}_{useOnlyBasicFacts}";
            if (proofTreeCache.ContainsKey(cacheKey))
            {
                node = CloneNode(proofTreeCache[cacheKey], depth);
                return node.IsProven;
            }

            node = new BackwardNode(factId, depth);

            var currentKnownFacts = useOnlyBasicFacts ? knownFacts.Where(f => !Facts[f].IsDerived).ToList() : knownFacts;

            if (currentKnownFacts.Contains(factId) &&
                (!Facts.ContainsKey(factId) || !Facts[factId].IsDerived))
            {
                node.IsProven = true;
                node.AlreadyKnown = true;
                proofTreeCache[cacheKey] = CloneNode(node, 0);
                return true;
            }

            if (depth >= 15)
            {
                node.IsProven = false;
                proofTreeCache[cacheKey] = CloneNode(node, 0); 
                return false;
            }

            if (visitedFacts.Contains(factId))
            {
                node.IsProven = false;
                return false;
            }

            visitedFacts.Add(factId);

            var applicableRules = Rules.Where(r => r.Conclusion == factId).ToList();

            foreach (var rule in applicableRules)
            {
                bool allPremisesProven = true;
                var childNodes = new List<BackwardNode>();

                foreach (var premise in rule.Premises)
                {
                    if (TryProveFact(premise, depth + 1, new HashSet<string>(visitedFacts), useOnlyBasicFacts, out var childNode))
                    {
                        childNodes.Add(childNode);
                    }
                    else
                    {
                        allPremisesProven = false;
                        break;
                    }
                }

                if (allPremisesProven && childNodes.Count > 0)
                {
                    node.AppliedRule = rule;
                    node.Children = childNodes;
                    node.IsProven = true;
                    visitedFacts.Remove(factId);
                    proofTreeCache[cacheKey] = CloneNode(node, 0); 
                    return true;
                }
            }

            node.IsProven = false;
            visitedFacts.Remove(factId);
            proofTreeCache[cacheKey] = CloneNode(node, 0); 
            return false;
        }

        private BackwardNode CloneNode(BackwardNode original, int newDepth)
        {
            if (original == null) return null;

            var cloned = new BackwardNode(original.FactId, newDepth)
            {
                AppliedRule = original.AppliedRule,
                IsProven = original.IsProven,
                IsGoal = original.IsGoal,
                AlreadyKnown = original.AlreadyKnown
            };

            foreach (var child in original.Children)
            {
                cloned.Children.Add(child);
            }

            return cloned;
        }

        public (bool isProven, BackwardNode rootNode) BackwardChaining(string goalFactId, bool useOnlyBasicFacts = false)
        {
            executionTrace.Clear();
            executionTrace.Add("=== НАЧАЛО ОБРАТНОГО ВЫВОДА ===");
            executionTrace.Add($"Цель: {goalFactId} - {Facts[goalFactId].Description}");

            if (!useOnlyBasicFacts && knownFacts.Contains(goalFactId) && Facts[goalFactId].DerivedBy != null)
            {
                executionTrace.Add($"Факт {goalFactId} уже был выведен прямым выводом");
                var proofRoot = BuildProofTreeForKnownFact(goalFactId, useOnlyBasicFacts);
                return (true, proofRoot);
            }

            var result = TryProveFact(goalFactId, 0, new HashSet<string>(), useOnlyBasicFacts, out var rootNode);
            rootNode.IsGoal = true;

            executionTrace.Add($"\n=== КОНЕЦ ОБРАТНОГО ВЫВОДА ===");
            executionTrace.Add($"Цель {(result ? "ДОСТИГНУТА" : "НЕ ДОСТИГНУТА")}");

            return (result, rootNode);
        }

        private BackwardNode BuildProofTreeForKnownFact(string factId, bool useOnlyBasicFacts)
        {
            string cacheKey = $"known_{factId}_{useOnlyBasicFacts}";
            if (proofTreeCache.ContainsKey(cacheKey))
            {
                return CloneNode(proofTreeCache[cacheKey], 0);
            }

            var proofRoot = new BackwardNode(factId, 0, true);
            proofRoot.IsProven = true;

            if (Facts[factId].DerivedBy != null)
            {
                var rule = Facts[factId].DerivedBy;
                proofRoot.AppliedRule = rule;

                executionTrace.Add($"Факт выведен правилом: {rule.Id} - {rule.Description}");
                executionTrace.Add("Реконструируем путь доказательства:");

                foreach (var premise in rule.Premises)
                {
                    var childNode = BuildChildProofTree(premise, 1, useOnlyBasicFacts);
                    proofRoot.AddChild(childNode);
                }
            }
            else
            {
                proofRoot.AlreadyKnown = true;
                executionTrace.Add($"Факт {factId} является исходным фактом");
            }

            proofTreeCache[cacheKey] = CloneNode(proofRoot, 0);
            return proofRoot;
        }

        private BackwardNode BuildChildProofTree(string factId, int depth, bool useOnlyBasicFacts)
        {
            string cacheKey = $"child_{factId}_{depth}_{useOnlyBasicFacts}";
            if (proofTreeCache.ContainsKey(cacheKey))
            {
                return CloneNode(proofTreeCache[cacheKey], depth);
            }

            var node = new BackwardNode(factId, depth);

            if (depth > 10)
            {
                node.IsProven = false;
                proofTreeCache[cacheKey] = CloneNode(node, depth);
                return node;
            }

            if (Facts.ContainsKey(factId) && Facts[factId].DerivedBy != null)
            {
                var rule = Facts[factId].DerivedBy;
                node.AppliedRule = rule;
                node.IsProven = true;

                executionTrace.Add($"  {factId} выведен правилом: {rule.Id}");

                foreach (var premise in rule.Premises)
                {
                    var childNode = BuildChildProofTree(premise, depth + 1, useOnlyBasicFacts);
                    node.AddChild(childNode);
                }
            }
            else
            {
                node.IsProven = true;
                node.AlreadyKnown = true;
                executionTrace.Add($"  {factId} - исходный факт");
            }

            proofTreeCache[cacheKey] = CloneNode(node, depth);
            return node;
        }

        private bool CheckIfNodeProven(BackwardNode node)
        {
            if (node == null) return false;

            if (provenCache.ContainsKey(node))
            {
                return provenCache[node];
            }

            if (node.AlreadyKnown && node.IsProven)
            {
                provenCache[node] = true;
                return true;
            }

            if (node.AppliedRule != null)
            {
                if (node.Children.Count == 0)
                {
                    provenCache[node] = false;
                    return false;
                }

                foreach (var child in node.Children)
                {
                    if (!CheckIfNodeProven(child))
                    {
                        provenCache[node] = false;
                        return false;
                    }
                }
                provenCache[node] = true;
                return true;
            }

            if (node.IsProven)
            {
                provenCache[node] = true;
                return true;
            }

            provenCache[node] = false;
            return false;
        }

        public void PrintBackwardTree(BackwardNode node, string indent = "", bool last = true)
        {
            if (node == null) return;

            if (printedNodes.Contains(node) && !node.IsGoal)
            {
                string factDescForRef = Facts.ContainsKey(node.FactId) ? Facts[node.FactId].Description : node.FactId;
                Console.WriteLine($"{indent}{(last ? "└── " : "├── ")}[ссылка] {node.FactId}: {factDescForRef}");
                return;
            }

            printedNodes.Add(node);

            bool isActuallyProven = CheckIfNodeProven(node);
            string status = isActuallyProven ? "[ДОКАЗАНО]" : "[НЕ ДОКАЗАНО]";
            string goalMark = node.IsGoal ? "! " : "";
            string knownMark = node.AlreadyKnown ? "[исходный] " : "";
            string factDesc = Facts.ContainsKey(node.FactId) ? Facts[node.FactId].Description : node.FactId;

            Console.WriteLine($"{indent}{(last ? "└── " : "├── ")}{goalMark}{node.FactId}: {knownMark}{factDesc} {status}");

            if (node.AppliedRule != null)
            {
                string ruleIndent = indent + (last ? "    " : "│   ");
                Console.WriteLine($"{ruleIndent}├─ Правило: {node.AppliedRule.Id}");
                Console.WriteLine($"{ruleIndent}└─ Описание: {node.AppliedRule.Description}");
            }

            string newIndent = indent + (last ? "    " : "│   ");
            for (int i = 0; i < node.Children.Count; i++)
            {
                PrintBackwardTree(node.Children[i], newIndent, i == node.Children.Count - 1);
            }
        }

        public List<string> GetBackwardExplanation(BackwardNode node)
        {
            var explanation = new List<string>();
            var visited = new HashSet<BackwardNode>();
            GetExplanationRecursive(node, explanation, 0, visited);
            return explanation;
        }

        private void GetExplanationRecursive(BackwardNode node, List<string> explanation, int depth, HashSet<BackwardNode> visited)
        {
            if (node == null) return;

            if (visited.Contains(node) && !node.IsGoal)
            {
                string indentForVisited = new string(' ', depth * 2);
                string factDescForVisited = Facts.ContainsKey(node.FactId) ? Facts[node.FactId].Description : node.FactId;
                explanation.Add($"{indentForVisited}[уже рассмотрен] {node.FactId} - {factDescForVisited}");
                return;
            }

            visited.Add(node);

            string indentStr = new string(' ', depth * 2);
            string factDesc = Facts.ContainsKey(node.FactId) ? Facts[node.FactId].Description : node.FactId;

            if (node.IsGoal)
            {
                explanation.Add($"{indentStr}Цель: {node.FactId} - {factDesc}");
            }
            else if (node.AlreadyKnown)
            {
                explanation.Add($"{indentStr}Исходный факт: {node.FactId} - {factDesc}");
                return;
            }
            else
            {
                explanation.Add($"{indentStr}Для доказательства требуется: {node.FactId} - {factDesc}");
            }

            if (node.AppliedRule != null)
            {
                explanation.Add($"{indentStr}  ├─ Применено правило: {node.AppliedRule.Id}");
                explanation.Add($"{indentStr}  └─ Описание: {node.AppliedRule.Description}");
                explanation.Add($"{indentStr}  Для этого необходимо доказать:");
            }

            foreach (var child in node.Children)
            {
                GetExplanationRecursive(child, explanation, depth + 1, visited);
            }
        }

        public void PrintExecutionTrace()
        {
            Console.WriteLine("\n=== ТРАССИРОВКА ВЫПОЛНЕНИЯ ===");
            foreach (var line in executionTrace)
            {
                Console.WriteLine(line);
            }
        }

        public void PrintKnownFacts()
        {
            Console.WriteLine("\n=== ИЗВЕСТНЫЕ ФАКТЫ ===");
            Console.WriteLine($"Всего: {knownFacts.Count} фактов");

            var groupedFacts = knownFacts
                .Where(id => Facts.ContainsKey(id))
                .Select(id => Facts[id])
                .GroupBy(f => f.Level)
                .OrderBy(g => g.Key);

            foreach (var group in groupedFacts)
            {
                Console.WriteLine($"\nУровень {group.Key}:");
                foreach (var fact in group.OrderBy(f => f.Id))
                {
                    string derivedMark = fact.IsDerived ? "[выведено] " : "[исходный] ";
                    Console.WriteLine($"  {fact.Id}: {derivedMark}{fact.Description} (уверенность: {fact.Confidence:F2})");
                }
            }
        }

        public List<string> GetKnownFacts()
        {
            return new List<string>(knownFacts);
        }
    }
}