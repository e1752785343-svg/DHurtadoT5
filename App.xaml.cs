namespace DHurtadoT5
{
    public partial class App : Application
    {
        public static Utils.PersonRepo personRepository {get;set;}
        public App(Utils.PersonRepo _personRepo)
        {
            InitializeComponent();
            personRepository= _personRepo;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Views.vPersona());
        }
    }
}