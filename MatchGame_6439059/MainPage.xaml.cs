namespace MatchGame_6439059
{
    public partial class MainPage : ContentPage
    {
        // Almacena la referencia al último botón presionado (permite valor nulo con '?')
        Button? ultimoButtonClicked;

        // Bandera para controlar si el usuario está buscando una pareja (segundo clic)
        bool encontrandoMatch = false;

        // Contador de parejas encontradas para verificar el fin del juego
        int parejasEncontradas = 0;

        // Contador de tiempo transcurrido en décimas de segundo
        int decimasSegundos = 0;

        // Temporizador nativo del Dispatcher para controlar el tiempo
        IDispatcherTimer timer;

        // Constructor de la página
        public MainPage()
        {
            // Inicializa los componentes de la interfaz XAML
            InitializeComponent();

            // Crea el temporizador vinculado al hilo principal
            timer = Dispatcher.CreateTimer();

            // Configura el intervalo a 100 milisegundos (0.1 segundos)
            timer.Interval = TimeSpan.FromMilliseconds(100);

            // Asigna el evento que se ejecuta en cada tick del temporizador
            timer.Tick += Timer_Tick;

            // Inicia la preparación del juego
            SetUpGame();
        }

        // Evento que se ejecuta cada 0.1 segundos cuando el timer está activo
        private void Timer_Tick(object? sender, EventArgs e)
        {
            // Incrementa las décimas de segundo
            decimasSegundos++;

            // Actualiza la etiqueta del tiempo formateando el valor a segundos
            lblTiempo.Text = $"Tiempo: {(decimasSegundos / 10F):F1}s";
        }

        // Método para configurar e inicializar una nueva partida
        private void SetUpGame()
        {
            // Banco global de emojis disponibles para selección aleatoria
            List<string> bancoEmojis = new List<string>()
            {
                "🐶", "🙈", "🦩", "🐘", "ZEBRA", "🦒", "🐍", "🐬",
                "🦁", "🐯", "🐱", "🐭", "🐹", "🐰", "🦊", "🐻"
            };

            // Generador de números aleatorios
            Random random = new Random();

            // Lista que almacenará las 8 parejas seleccionadas aleatoriamente
            List<string> animalEmoji = new List<string>();

            // Bucle para seleccionar 8 emojis aleatorios sin repetir del banco global
            for (int i = 0; i < 8; i++)
            {
                // Elige un índice aleatorio del banco
                int indexAleatorio = random.Next(bancoEmojis.Count);

                // Obtiene el emoji seleccionado
                string emojiElegido = bancoEmojis[indexAleatorio];

                // Agrega dos copias del mismo emoji a la lista del juego
                animalEmoji.Add(emojiElegido);
                animalEmoji.Add(emojiElegido);

                // Elimina el emoji del banco para evitar repeticiones
                bancoEmojis.RemoveAt(indexAleatorio);
            }

            // Asigna un emoji aleatorio a cada botón del Grid
            foreach (var child in Grid1.Children)
            {
                // Verifica que el elemento hijo sea un Botón
                if (child is Button button)
                {
                    // Obtiene un índice aleatorio de la lista de 16 emojis elegidos
                    int index = random.Next(animalEmoji.Count);

                    // Asigna el emoji como texto del botón
                    button.Text = animalEmoji[index];

                    // Asegura que el botón sea visible
                    button.IsVisible = true;

                    // Elimina el emoji asignado de la lista
                    animalEmoji.RemoveAt(index);
                }
            }

            // Reinicia los contadores del estado del juego
            parejasEncontradas = 0;
            decimasSegundos = 0;
            encontrandoMatch = false;
            ultimoButtonClicked = null;

            // Actualiza los textos informativos en pantalla
            lblTiempo.Text = "Tiempo: 0.0s";
            lblMensaje.Text = "¡Encuentra todas las parejas!";

            // Detiene el temporizador y lo reinicia desde cero
            timer.Stop();
            timer.Start();
        }

        // Manejador del evento Clic en los botones de fichas
        private void Button_Clicked(object? sender, EventArgs e)
        {
            // Convierte el remitente del evento a un objeto de tipo Button
            Button? button = sender as Button;

            // Si el objeto no es un botón válido, sale de la función
            if (button == null) return;

            // Primer clic: Oculta la ficha y guarda cuál fue presionada
            if (encontrandoMatch == false)
            {
                // Oculta el botón seleccionado
                button.IsVisible = false;

                // Guarda la referencia del botón actual
                ultimoButtonClicked = button;

                // Cambia la bandera para indicar que se espera el segundo clic
                encontrandoMatch = true;
            }
            // Segundo clic - Acierto: Si los emojis coinciden
            else if (ultimoButtonClicked != null && button.Text == ultimoButtonClicked.Text)
            {
                // Incrementa el número de parejas encontradas
                parejasEncontradas++;

                // Oculta el segundo botón
                button.IsVisible = false;

                // Reinicia la bandera para buscar la siguiente pareja
                encontrandoMatch = false;

                // Si se encontraron las 8 parejas, finaliza la partida
                if (parejasEncontradas == 8)
                {
                    // Detiene el tiempo del temporizador
                    timer.Stop();

                    // Muestra el mensaje final con el tiempo logrado
                    lblMensaje.Text = $"¡Felicidades! Completado en {(decimasSegundos / 10F):F1}s";
                }
            }
            // Segundo clic - Fallo: Si los emojis no coinciden
            else
            {
                // Restaura la visibilidad de ambos botones
                if (ultimoButtonClicked != null)
                {
                    ultimoButtonClicked.IsVisible = true;
                }
                button.IsVisible = true;

                // Reinicia la bandera para intentar de nuevo
                encontrandoMatch = false;
            }
        }

        // Manejador del botón manual de reinicio
        private void Reiniciar_Clicked(object? sender, EventArgs e)
        {
            // Inicia una nueva partida restableciendo las fichas y el tiempo
            SetUpGame();
        }
    }
}