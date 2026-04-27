namespace EGA10
{
    internal class Program
    {
        private static int populationSize = 20;
        private static List<Individual> population = new List<Individual>();
        private static int generation = 0;

        static void Main()
        {
            Console.WriteLine("Evolutionary Genetic Algorithm");

            OrderChoice initializationMethod = ChooseInitializationMethod();
            if (initializationMethod == null) return;

            var settings = ChooseAlgorithmSettings();
            populationSize = settings.PopulationSize;

            InitializePopulation(initializationMethod);
            Console.WriteLine("\nInitial Population:");
            PrintAllIndividuals();

            RunEvolutionaryAlgorithm(settings);
            ShowFinalResults();
        }

        static OrderChoice ChooseInitializationMethod()
        {
            Console.WriteLine("\nInitial Population Method:");
            Console.WriteLine("1. Random");
            Console.WriteLine("2. Controlled Random");
            Console.WriteLine("3. Greedy Heuristic");
            Console.WriteLine("0. Exit");
            Console.Write("Your choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) || choice == 0)
                return null;

            return choice switch
            {
                1 => Individual.RandomOrder,
                2 => Individual.ControlRandomOrder,
                3 => Individual.GreedyOrder,
                _ => Individual.RandomOrder
            };
        }

        static void InitializePopulation(OrderChoice method)
        {
            population.Clear();
            for (int i = 0; i < populationSize; i++)
            {
                population.Add(new Individual(method));
            }
        }

        static AlgorithmSettings ChooseAlgorithmSettings()
        {
            var settings = new AlgorithmSettings();

            Console.WriteLine("\nAlgorithm Settings:");

            Console.Write("Population Size: ");
            settings.PopulationSize = int.Parse(Console.ReadLine());

            Console.WriteLine("\nParent Selection:");
            Console.WriteLine("1. Random");
            Console.WriteLine("2. Positive Assortative");
            Console.WriteLine("3. Negative Assortative");
            Console.Write("Your choice: ");
            settings.ParentSelectionMethod = int.Parse(Console.ReadLine());

            Console.WriteLine("\nCrossover Operator:");
            Console.WriteLine("1. Order Crossover (OX)");
            Console.WriteLine("2. Partially Mapped Crossover (PMC)");
            Console.WriteLine("3. Position-based Crossover (PBX)");
            Console.Write("Your choice: ");
            settings.CrossoverMethod = int.Parse(Console.ReadLine());

            Console.WriteLine("\nMutation Operator:");
            Console.WriteLine("1. Swap Mutation");
            Console.WriteLine("2. Inversion Mutation");
            Console.WriteLine("3. Scramble Mutation");
            Console.Write("Your choice: ");
            settings.MutationMethod = int.Parse(Console.ReadLine());

            Console.WriteLine("\nSelection Operator:");
            Console.WriteLine("1. Roulette Selection");
            Console.WriteLine("2. Tournament Selection");
            Console.WriteLine("3. Rank Selection");
            Console.Write("Your choice: ");
            settings.SelectionMethod = int.Parse(Console.ReadLine());

            Console.WriteLine("\nConstraint Handling:");
            Console.WriteLine("1. My Method (repair)");
            Console.WriteLine("2. Penalty Method");
            Console.WriteLine("3. Elimination");
            Console.WriteLine("4. No Constraints");
            Console.Write("Your choice: ");
            settings.ConstraintMethod = int.Parse(Console.ReadLine());

            Console.WriteLine("\nGeneration Strategy:");
            Console.WriteLine("1. Elitist (p+c)");
            Console.WriteLine("2. (p,c)");
            Console.Write("Your choice: ");
            settings.GenerationStrategy = int.Parse(Console.ReadLine());

            Console.Write("\nMax Generations: ");
            settings.MaxGenerations = int.Parse(Console.ReadLine());

            Console.Write("Output Step (generations between prints): ");
            settings.OutputStep = int.Parse(Console.ReadLine());

            return settings;
        }

        static void RunEvolutionaryAlgorithm(AlgorithmSettings settings)
        {
            var constraints = new Constraints();
            var mutations = new Mutations();
            var selections = new Selections();
            var generationHandler = new Generation(population, new List<Individual>());

            Console.WriteLine("\nStarting Algorithm...");

            while (generation < settings.MaxGenerations && !StopConditionMethod(population))
            {
                generation++;

                if (generation == 1 || generation % settings.OutputStep == 0)
                {
                    Console.WriteLine($"\n=== Generation {generation} ===");

                    var bestIndividual = population.OrderByDescending(ind => ind.Fitness).First();
                    Console.WriteLine("\nBest Individual:");
                    Console.WriteLine($"  Encoding (Order): {string.Join(" ", bestIndividual.Order.Select(x => x.ToString().PadLeft(2)))}");
                    Console.WriteLine($"  Late (penalty): {bestIndividual.Late}");
                    Console.WriteLine($"  Fitness: {bestIndividual.Fitness:F6}");

                    Console.WriteLine("\nAll Individuals in Population:");
                    PrintAllIndividuals();
                }

                var parents = SelectParents(population, settings.ParentSelectionMethod);
                var children = ApplyCrossover(parents, settings.CrossoverMethod, generationHandler);
                ApplyMutation(children, settings.MutationMethod, mutations);
                ApplyConstraints(children, settings.ConstraintMethod, constraints);
                EvaluatePopulation(children);
                population = FormNewGeneration(population, children, settings, selections, generationHandler);
            }
        }

        static (Individual, Individual) SelectParents(List<Individual> pop, int method)
        {
            return method switch
            {
                1 => Parents.RandomParents(pop),
                2 => Parents.PositiveAssortParents(pop),
                3 => Parents.NegativeAssortParents(pop),
                _ => Parents.RandomParents(pop)
            };
        }

        static List<Individual> ApplyCrossover((Individual, Individual) parents, int method, Generation genHandler)
        {
            var parentList = new List<Individual> { parents.Item1, parents.Item2 };

            return method switch
            {
                1 => genHandler.OrderCrossover(parentList),
                2 => genHandler.PartiallyMappedCrossover(parentList),
                3 => genHandler.PositionbasedCrossover(parentList),
                _ => genHandler.OrderCrossover(parentList)
            };
        }

        static void ApplyMutation(List<Individual> children, int method, Mutations mutations)
        {
            foreach (var child in children)
            {
                if (Individual.random.NextDouble() < 0.3)
                {
                    switch (method)
                    {
                        case 1: mutations.SwapMutation(child); break;
                        case 2: mutations.InversionMutation(child); break;
                        case 3: mutations.ScrambleMutation(child); break;
                        default: mutations.SwapMutation(child); break;
                    }
                }
            }
        }

        static void ApplyConstraints(List<Individual> children, int method, Constraints constraints)
        {
            switch (method)
            {
                case 1:
                    for (int i = 0; i < children.Count; i++)
                        children[i] = constraints.MyConstraint(children[i]);
                    break;
                case 2:
                    for (int i = 0; i < children.Count; i++)
                        constraints.FineContraint(children[i]);
                    break;
                case 3:
                    var validChildren = new List<Individual>();
                    foreach (var child in children)
                    {
                        var processed = constraints.EliminateContraint(child);
                        if (processed != null)
                            validChildren.Add(processed);
                    }
                    children.Clear();
                    children.AddRange(validChildren);
                    break;
                case 4:
                    break;
            }
        }

        static void EvaluatePopulation(List<Individual> pop)
        {
            foreach (var ind in pop)
            {
                ind.Late = ind.LateCalculate();
                ind.Fitness = 1.0 / (ind.Late + 1);
            }
        }

        static List<Individual> FormNewGeneration(List<Individual> parents, List<Individual> children,
                                                AlgorithmSettings settings, Selections selections,
                                                Generation genHandler)
        {
            genHandler.Parents = parents;
            genHandler.Children = children;

            List<Individual> selectedParents = settings.SelectionMethod switch
            {
                1 => selections.RouletteSelection(parents),
                2 => selections.TournamentSelection(parents),
                3 => selections.RankSelection(parents),
                _ => selections.RouletteSelection(parents)
            };

            return settings.GenerationStrategy switch
            {
                1 => genHandler.MuNLambda(),
                2 => genHandler.NoMuLambda(),
                _ => genHandler.MuNLambda()
            };
        }

        static void ShowFinalResults()
        {
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("ALGORITHM FINISHED");
            Console.WriteLine($"Total Generations: {generation}");

            var bestIndividual = population.OrderByDescending(ind => ind.Fitness).First();
            var worstIndividual = population.OrderBy(ind => ind.Fitness).First();

            Console.WriteLine("\n=== BEST INDIVIDUAL ===");
            Console.WriteLine($"Encoding (Order): {string.Join(" ", bestIndividual.Order.Select(x => x.ToString().PadLeft(2)))}");
            Console.WriteLine($"Late (total penalty): {bestIndividual.Late}");
            Console.WriteLine($"Fitness: {bestIndividual.Fitness:F6}");

            Console.WriteLine("\n=== WORST INDIVIDUAL ===");
            Console.WriteLine($"Late (total penalty): {worstIndividual.Late}");
            Console.WriteLine($"Fitness: {worstIndividual.Fitness:F6}");

            Console.WriteLine("\n=== POPULATION STATISTICS ===");
            Console.WriteLine($"Population Size: {population.Count}");
            Console.WriteLine($"Average Fitness: {population.Average(ind => ind.Fitness):F6}");
            Console.WriteLine($"Median Fitness: {population.OrderBy(ind => ind.Fitness).Skip(population.Count / 2).First().Fitness:F6}");
            Console.WriteLine($"Fitness Range: {population.Max(ind => ind.Fitness) - population.Min(ind => ind.Fitness):F6}");

            Console.WriteLine("\n=== FINAL POPULATION (ALL INDIVIDUALS) ===");
            PrintAllIndividuals();
        }

        static void PrintAllIndividuals()
        {
            Console.WriteLine("ID | Encoding (Order)                     | Late | Fitness");
            Console.WriteLine(new string('-', 65));

            for (int i = 0; i < population.Count; i++)
            {
                var ind = population[i];
                string orderStr = string.Join(" ", ind.Order.Select(x => x.ToString().PadLeft(2)));
                Console.WriteLine($"{i + 1,2} | {orderStr} | {ind.Late,5} | {ind.Fitness,10:F6}");
            }
        }

        public static bool StopConditionMethod(List<Individual> population)
        {
            if (population.Count == 0) return true;

            double maxFitness = population.Max(x => x.Fitness);
            double minFitness = population.Min(x => x.Fitness);
            double spread = 0.00001;

            return (maxFitness - minFitness < spread);
        }

        class AlgorithmSettings
        {
            public int PopulationSize { get; set; } = 20;
            public int ParentSelectionMethod { get; set; } = 1;
            public int CrossoverMethod { get; set; } = 1;
            public int MutationMethod { get; set; } = 1;
            public int SelectionMethod { get; set; } = 1;
            public int ConstraintMethod { get; set; } = 1;
            public int GenerationStrategy { get; set; } = 1;
            public int MaxGenerations { get; set; } = 100;
            public int OutputStep { get; set; } = 10;
        }
    }
}