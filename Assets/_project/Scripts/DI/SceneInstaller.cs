using MultiTimerProject;
using UnityEngine;
using Zenject;

namespace _project.Scripts.DI
{
    public sealed class SceneInstaller : MonoInstaller<SceneInstaller>
    {
        [SerializeField] private SceneInstallerHelper _helper;


        public override void InstallBindings()
        {
            BindInput();

            BindMultimeterSystem();

            BindSwitcherSystem();
        }

        private void BindSwitcherSystem()
        {
            Container.BindInterfacesAndSelfTo<SwitcherSystem>().AsSingle()
                .WithArguments(_helper.SwitcherModeAnglesConfig);

            Container.BindInterfacesAndSelfTo<SwitcherAdapter>().AsSingle().WithArguments(_helper.SwitcherView);
        }

        private void BindMultimeterSystem()
        {
            Container.Bind<MultimeterSystem>().AsSingle().WithArguments(_helper.MultimeterConfig);

            Container.BindInterfacesAndSelfTo<MultimeterAdapter>().AsSingle().WithArguments(_helper.MultimeterView);
        }

        private void BindInput()
        {
            Container.BindInterfacesAndSelfTo<ScrollInput>().AsSingle();

            Container.BindInterfacesAndSelfTo<InputController>().AsSingle();
        }
    }
}
