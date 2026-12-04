using Xunit;

// Browser tests share one running app + database, so run them one at a time.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
