using SakaiKasahara.Algorithm;
using SakaiKasahara.Algorithm.Interfaces;
using SakaiKasahara.Engine;
using SakaiKasahara.Engine.Interfaces;

ISakaiKasaharaAlgorithm algorithm = new SakaiKasaharaAlgorithm();
IEngine engine = new Engine(algorithm);
engine.Run();
