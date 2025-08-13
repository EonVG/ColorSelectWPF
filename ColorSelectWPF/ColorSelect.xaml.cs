using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ColorSelectWPF
{
    /// <summary>
    /// Lógica de interacción para ColorSelect.xaml
    /// </summary>
    public partial class ColorSelect : UserControl
    {
        Color ColorSelected = Color.FromRgb(0,0,0);
        public ColorSelect()
        {
            InitializeComponent();
            this.Loaded += ColorSelect_Loaded;
        }
        
        public Color GetColorSelect()
        {
            return ColorSelected;
        }
        private void DrawHueGradient()
        {
            HueCanvas.Children.Clear();

            // Crear un rectángulo con gradiente de matices
            Rectangle hueRect = new Rectangle
            {
                Width = HueCanvas.ActualWidth,
                Height = HueCanvas.ActualHeight
            };

            // Gradiente horizontal para los matices
            LinearGradientBrush hueBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 0)
            };

            // Añadir los colores del arcoiris (espectro HSL)
            hueBrush.GradientStops.Add(new GradientStop(Colors.Red, 0.0));
            hueBrush.GradientStops.Add(new GradientStop(Colors.Yellow, 0.17));
            hueBrush.GradientStops.Add(new GradientStop(Colors.Lime, 0.33));
            hueBrush.GradientStops.Add(new GradientStop(Colors.Cyan, 0.5));
            hueBrush.GradientStops.Add(new GradientStop(Colors.Blue, 0.67));
            hueBrush.GradientStops.Add(new GradientStop(Colors.Magenta, 0.83));
            hueBrush.GradientStops.Add(new GradientStop(Colors.Red, 1.0));

            hueRect.Fill = hueBrush;
            HueCanvas.Children.Add(hueRect);
        }
        private void DrawLuminosityGradient()
        {
            BrilloCanvas.Children.Clear();

            Rectangle gradientRect = new Rectangle
            {
                Width = BrilloCanvas.ActualWidth,
                Height = BrilloCanvas.ActualHeight
            };

            // Gradiente vertical de blanco (arriba) a negro (abajo)
            LinearGradientBrush gradient = new LinearGradientBrush
            {
                StartPoint = new Point(0.5, 0),  // Centro arriba
                EndPoint = new Point(0.5, 1)     // Centro abajo
            };

            gradient.GradientStops.Add(new GradientStop(Colors.White, 0.0));
            gradient.GradientStops.Add(new GradientStop(Colors.Black, 1.0));

            gradientRect.Fill = gradient;
            BrilloCanvas.Children.Add(gradientRect);
        }
        private void DrawSelectionIndicator(Point position)
        {
            // Eliminar indicador anterior
            var oldIndicator = HueCanvas.Children.OfType<Ellipse>().FirstOrDefault();
            if (oldIndicator != null) HueCanvas.Children.Remove(oldIndicator);

            // Crear nuevo indicador
            Ellipse indicator = new Ellipse
            {
                Width = 10,
                Height = 10,
                Stroke = Brushes.White,
                StrokeThickness = 2,
                Fill = Brushes.Transparent
            };

            Canvas.SetLeft(indicator, position.X - indicator.Width / 2);
            Canvas.SetTop(indicator, position.Y - indicator.Height / 2);

            HueCanvas.Children.Add(indicator);
        }

        private void SetupEventHandlers()
        {
            HueCanvas.MouseDown += HueCanvas_MouseDown;
            HueCanvas.MouseMove += HueCanvas_MouseMove;
            BrilloSlider.ValueChanged += BrilloSlider_ValueChanged;

            Value_Matiz.PreviewTextInput += NumericTextBox_PreviewTextInput;
            Value_Saturacion.PreviewTextInput += NumericTextBox_PreviewTextInput;
            Value_Luminosidad.PreviewTextInput += NumericTextBox_PreviewTextInput;
            Value_Rojo.PreviewTextInput += NumericTextBox_PreviewTextInput;
            Value_Verde.PreviewTextInput += NumericTextBox_PreviewTextInput;
            Value_Azul.PreviewTextInput += NumericTextBox_PreviewTextInput;
        }

        
        private void ColorSelect_Loaded(object sender, RoutedEventArgs e)
        {
            DrawHueGradient();
            DrawLuminosityGradient();
            SetupEventHandlers();
        }      
        private void HueCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            UpdateSelectedColor(e.GetPosition(HueCanvas));
        }
        private void HueCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                UpdateSelectedColor(e.GetPosition(HueCanvas));
            }
        }
        private void BrilloSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // Cuando cambia el brillo, actualizar el color
            if (HueCanvas.IsLoaded)
            {
                // Convertir luminosidad (0-100%) a posición Y (0 a Height)
                double yPosition = HueCanvas.ActualHeight * (1 - (e.NewValue / 100));

                UpdateSelectedColor(new Point(
                    HueCanvas.ActualWidth * (double.Parse(Value_Matiz.Text) / 360),
                    yPosition));
            }
        }
        private void UpdateColorValues(double hue, double saturation, double lightness, Color rgbColor)
        {
            Value_Matiz.Text = ((int)hue).ToString();
            Value_Saturacion.Text = ((int)(saturation * 100)).ToString();
            Value_Luminosidad.Text = ((int)(lightness * 100)).ToString();

            Value_Rojo.Text = rgbColor.R.ToString();
            Value_Verde.Text = rgbColor.G.ToString();
            Value_Azul.Text = rgbColor.B.ToString();

            ColorSelected = rgbColor;

            Value_Hex.Text = GetHexColor();

            SolidColorBrush brush = new SolidColorBrush(ColorSelected);
            
            this.ColorSelectedBorder.Background = brush;
        }
        private void NumericTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Solo permitir números
            e.Handled = !int.TryParse(e.Text, out _);
        }
        public string GetHexColor()
        {
            return $"#{ColorSelected.R:X2}{ColorSelected.G:X2}{ColorSelected.B:X2}";
        }
        private void UpdateSelectedColor(Point position)
        {
            /*
            // Normalizar la posición X (0 a 1)
            double x = Math.Max(0, Math.Min(1, position.X / HueCanvas.ActualWidth));

            // Calcular el matiz (0-360°)
            double hue = x * 360;

            // Obtener el brillo del slider (0-255)
            double brightness = BrilloSlider.Value;

            // Convertir HSL a RGB
            Color color = HslToRgb(hue, 1.0, brightness / 255.0);
            */

            //double hue = (position.X / HueCanvas.ActualWidth) * 360;
            // Normalizar la posición X (0 a 1)
            double x = Math.Max(0, Math.Min(1, position.X / HueCanvas.ActualWidth));
            // Calcular el matiz (0-360°)
            double hue = x * 360;
            double saturation = 1.0; // Máxima saturación en selector básico
            double lightness = BrilloSlider.Value / 100.0; // Convertir a 0-1
                                                           // Convertir HSL a RGB
            
            Color color = HslToRgb(hue, saturation, lightness);


            // Actualizar los TextBoxes
            UpdateColorValues(hue, saturation, lightness, color);
            DrawSelectionIndicator(position);
        }
        private Color HslToRgb(double h, double s, double l)
        {
            h = h % 360;
            s = Math.Max(0, Math.Min(1, s));
            l = Math.Max(0, Math.Min(1, l));

            double c = (1 - Math.Abs(2 * l - 1)) * s;
            double x = c * (1 - Math.Abs((h / 60) % 2 - 1));
            double m = l - c / 2;

            double r, g, b;

            if (h >= 0 && h < 60)
            {
                r = c; g = x; b = 0;
            }
            else if (h >= 60 && h < 120)
            {
                r = x; g = c; b = 0;
            }
            else if (h >= 120 && h < 180)
            {
                r = 0; g = c; b = x;
            }
            else if (h >= 180 && h < 240)
            {
                r = 0; g = x; b = c;
            }
            else if (h >= 240 && h < 300)
            {
                r = x; g = 0; b = c;
            }
            else
            {
                r = c; g = 0; b = x;
            }

            return Color.FromRgb(
                (byte)((r + m) * 255),
                (byte)((g + m) * 255),
                (byte)((b + m) * 255));
        }
    }
}
