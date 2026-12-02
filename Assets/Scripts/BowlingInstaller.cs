using UnityEngine;
using Zenject;

public class BowlingInstaller : MonoInstaller
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private BowlingHUD bowlingHUD;

    public override void InstallBindings()
    {
        Container.Bind<BowlingScore>().AsSingle();
        Container.Bind<BowlingHUD>().FromInstance(bowlingHUD).AsSingle();
        Container.Bind<GameManager>().FromInstance(gameManager).AsSingle();
    }
}
