using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp_HW17
{
    public partial class ColorController : UserControl
    {
        public static readonly DependencyProperty ColorProperty =
            DependencyProperty.Register(nameof(Color), typeof(Color), typeof(ColorController),
                new FrameworkPropertyMetadata(
                    Colors.Black,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnColorChanged));

        

        public static readonly DependencyProperty RedProperty =
            DependencyProperty.Register(nameof(Red), typeof(byte), typeof(ColorController),
                new FrameworkPropertyMetadata((byte)0, OnChannelChanged));

        public static readonly DependencyProperty GreenProperty =
            DependencyProperty.Register(nameof(Green), typeof(byte), typeof(ColorController),
                new FrameworkPropertyMetadata((byte)0, OnChannelChanged));

        public static readonly DependencyProperty BlueProperty =
            DependencyProperty.Register(nameof(Blue), typeof(byte), typeof(ColorController),
                new FrameworkPropertyMetadata((byte)0, OnChannelChanged));
        public static readonly DependencyProperty AlphaProperty =
            DependencyProperty.Register(nameof(Alpha), typeof(byte), typeof(ColorController),
                new FrameworkPropertyMetadata((byte)255, OnChannelChanged));



        public Color Color { get => (Color)GetValue(ColorProperty); set => SetValue(ColorProperty, value); }
        public byte Red { get => (byte)GetValue(RedProperty); set => SetValue(RedProperty, value); }
        public byte Green { get => (byte)GetValue(GreenProperty); set => SetValue(GreenProperty, value); }
        public byte Blue { get => (byte)GetValue(BlueProperty); set => SetValue(BlueProperty, value); }
        public byte Alpha { get => (byte)GetValue(AlphaProperty); set => SetValue(AlphaProperty, value); }

        public ColorController() { InitializeComponent(); }

        // биты в цвет
        private static void OnChannelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var colorIndex = (ColorController)d;
            var newColor = colorIndex.Color;
            if (e.Property == AlphaProperty) newColor.A = (byte)e.NewValue;
            else if (e.Property == RedProperty) newColor.R = (byte)e.NewValue;
            else if (e.Property == GreenProperty) newColor.G = (byte)e.NewValue;
            else if (e.Property == BlueProperty) newColor.B = (byte)e.NewValue;
            colorIndex.Color = newColor;
        }

        // цвет в биты
        private static void OnColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var colorIndex = (ColorController)d;
            var newColor = (Color)e.NewValue;
            colorIndex.Red = newColor.R;
            colorIndex.Green = newColor.G;
            colorIndex.Blue = newColor.B;
            colorIndex.Alpha = newColor.A;

            colorIndex.RaiseEvent(new RoutedPropertyChangedEventArgs<Color>(
       (Color)e.OldValue, newColor, ColorChangedEvent));
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) { }
        public static readonly RoutedEvent ColorChangedEvent =
    EventManager.RegisterRoutedEvent(
        nameof(ColorChanged), RoutingStrategy.Bubble,
        typeof(RoutedPropertyChangedEventHandler<Color>), typeof(ColorController));

        public event RoutedPropertyChangedEventHandler<Color> ColorChanged
        {
            add => AddHandler(ColorChangedEvent, value);
            remove => RemoveHandler(ColorChangedEvent, value);
        }
    }
}