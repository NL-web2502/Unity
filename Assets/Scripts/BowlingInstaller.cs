using UnityEngine;
using Zenject;

public class BowlingInstaller : MonoInstaller
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private BowlingHUD bowlingHUD;

    public override void InstallBindings()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        if (bowlingHUD == null)
            bowlingHUD = FindObjectOfType<BowlingHUD>();

        if (gameManager == null)
        {
            Debug.LogError("BowlingInstaller: GameManager не найден в сцене.");
            return;
        }

        if (bowlingHUD == null)
        {
            Debug.LogError("BowlingInstaller: BowlingHUD не найден в сцене.");
            return;
        }

        Container.Bind<BowlingScore>().AsSingle();
        Container.Bind<BowlingHUD>().FromInstance(bowlingHUD).AsSingle();
        Container.Bind<GameManager>().FromInstance(gameManager).AsSingle();
    }
}
