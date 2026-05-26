namespace general.view
{
    public interface ISystemBase
    {

        void SystemBegin(ViewController _mController);

        void SystemUpdate();

        void SystemPause();

        void SystemContinue();

        void SystemRelease();

        void ChangeState(EngineState _engineState);
    }
}