using UnityEngine;

public class FastaReduxBench : BenchmarkBase {
    private const int DEFAULT_N = 2500;
    
    protected override void Init() {
        BenchmarkName = "Fasta Redux";
        MaxRecommendedIterations = 10000;
        
        Benchmarks.Add(new BenchmarkData("Fasta Redux", () => {
            FastaRedux.Run(DEFAULT_N);
        }));
    }
}
