using Xunit;

// Every test runs the tool's Main and captures what it prints. Console.Out and Console.Error are
// process-wide, so two tests running at once would read each other's output.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
