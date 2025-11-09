using epugaS5.Clases;

namespace epugaS5
{
    public partial class App : Application
    {
        public static Clases.PersonaRepository personRepo { get; set; }
        public App(PersonaRepository personaRepository)
        {
            InitializeComponent();
            personRepo = personaRepository;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Views.vPersona());
        }
    }
}