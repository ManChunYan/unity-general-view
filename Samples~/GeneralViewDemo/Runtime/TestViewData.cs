namespace general.view
{
    public class TestViewData : IViewData
    {
        public string Message { get; }

        public TestViewData(string message)
        {
            Message = message;
        }

        public override string ToString()
        {
            return Message;
        }
    }
}
