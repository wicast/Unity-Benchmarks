using UnityEngine;

public class NBodyBench : BenchmarkBase {
    private const int DEFAULT_ITERATIONS = 100;
    
    protected override void Init() {
        BenchmarkName = "N-Body Simulation";
        MaxRecommendedIterations = 1000;
        
        Benchmarks.Add(new BenchmarkData("N-Body", () => {
            NBody.Run(DEFAULT_ITERATIONS);
        }));
    }
}
