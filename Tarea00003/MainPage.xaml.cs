using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.ApplicationModel;

namespace Tarea00003
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnIniciarClicked(object sender, EventArgs e)
        {
            // --- Acelerómetro ---
            if (Accelerometer.Default.IsSupported)
            {
                Accelerometer.Default.ReadingChanged += (s, args) =>
                {
                    var data = args.Reading;
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        lblAcelerometro.Text =
                            $"Acelerómetro:\nX={data.Acceleration.X:F2}, Y={data.Acceleration.Y:F2}, Z={data.Acceleration.Z:F2}";
                    });
                };
                Accelerometer.Default.Start(SensorSpeed.UI);
            }

            // --- Brújula ---
            if (Compass.Default.IsSupported)
            {
                Compass.Default.ReadingChanged += (s, args) =>
                {
                    var data = args.Reading;
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        lblBrujula.Text = $"Brújula:\n{data.HeadingMagneticNorth:F2}° respecto al norte magnético";
                    });
                };
                Compass.Default.Start(SensorSpeed.UI);
            }

            // --- Barómetro ---
            if (Barometer.Default.IsSupported)
            {
                Barometer.Default.ReadingChanged += (s, args) =>
                {
                    var data = args.Reading;
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        lblBarometro.Text = $"Barómetro:\nPresión={data.PressureInHectopascals:F2} hPa";
                    });
                };
                Barometer.Default.Start(SensorSpeed.UI);
            }

            // --- Giroscopio ---
            if (Gyroscope.Default.IsSupported)
            {
                Gyroscope.Default.ReadingChanged += (s, args) =>
                {
                    var data = args.Reading;
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        lblGiroscopio.Text =
                            $"Giroscopio:\nX={data.AngularVelocity.X:F2}, Y={data.AngularVelocity.Y:F2}, Z={data.AngularVelocity.Z:F2}";
                    });
                };
                Gyroscope.Default.Start(SensorSpeed.UI);
            }
        }

        private void OnDetenerClicked(object sender, EventArgs e)
        {
            // Detiene los sensores activos
            if (Accelerometer.Default.IsMonitoring) Accelerometer.Default.Stop();
            if (Compass.Default.IsMonitoring) Compass.Default.Stop();
            if (Barometer.Default.IsMonitoring) Barometer.Default.Stop();
            if (Gyroscope.Default.IsMonitoring) Gyroscope.Default.Stop();
        }
    }
}