// The framework keeps process wide counters (live APO instances, server locks) that the
// activation tests assert on, so the tests must not run in parallel.
[assembly: NotInParallel]