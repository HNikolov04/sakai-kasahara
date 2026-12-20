using SakaiKasahara.Algorithm;
using SakaiKasahara.Algorithm.Interfaces;
using SakaiKasahara.Startup.Engine;
using SakaiKasahara.Startup.Engine.Interfaces;
using SakaiKasahara.Startup.Steps;
using SakaiKasahara.Startup.Steps.Interfaces;

ISakaiKasaharaAlgorithm algorithm = new SakaiKasaharaAlgorithm();
IExecutionSteps steps = new ExecutionSteps(algorithm);
IEngine engine = new Engine(steps);

engine.Run();
