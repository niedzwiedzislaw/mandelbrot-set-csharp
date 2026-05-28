using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mandelbrot_Set
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void XSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            XField.Text = $"{e.NewValue}";
            Draw();
        }

        private void YSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            YField.Text = $"{e.NewValue}";
            Draw();
        }

        private void ScaleSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            ScaleField.Text = $"{e.NewValue}";
            Draw();
        }

        private void IterationsSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            IterationsField.Text = $"{Convert.ToInt32(e.NewValue)}";
            Draw();
        }

        private void ComparisonSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            ComparisonField.Text = $"{e.NewValue}";
            Draw();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
           // Draw();
        }
       
        private void Draw()
        {
            try
            {
                Console.WriteLine($"{ImageBox.ActualWidth } x {ImageBox.ActualHeight }");
                int w = Convert.ToInt32(ImageBox.ActualWidth);
                int h = Convert.ToInt32(ImageBox.ActualHeight);
                double tx = (XSlider.Value);
                double ty = (YSlider.Value);
                int i = Convert.ToInt32(IterationSlider.Value);
                WriteableBitmap writeableBitmap = new WriteableBitmap(
                    w,
                    h,
                    96,
                    96,
                    PixelFormats.Bgr32,
                    null);
                Image.Source = writeableBitmap;

                double axisRatio = ScaleSlider.Value / w;

                writeableBitmap.Lock();
                IntPtr pBackBuffer = writeableBitmap.BackBuffer;
                for (int cy = 0; cy < h; cy++)
                {
                    for (int cx = 0; cx < w; cx++)
                    {
                        double x = M.T(cx - w / 2, tx, axisRatio);
                        double y = M.T(cy - h / 2, ty, axisRatio);
                            var m = M.M3(i, 3, x, y);
                            var a = Convert.ToInt32(255*m / i);
                            unsafe
                            {
                                // Compute the pixel's color.
                                int color_data = a << 16; // R
                                color_data |= a << 8;   // G
                                color_data |= a << 0;   // B

                                // Assign the color data to the pixel.
                                *((int*)pBackBuffer) = color_data;
                            }
                            //writeableBitmap.AddDirtyRect(new Int32Rect(cx, cy, 1, 1));
                        pBackBuffer += 4;
                    }
                }
                writeableBitmap.AddDirtyRect(new Int32Rect(0, 0, w, h));
                writeableBitmap.Unlock();
            } catch(Exception e)
            {

            }
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            Draw();
        }

        private void XField_TextChanged(object sender, TextChangedEventArgs e)
        {
            try { 
                XSlider.Value = Convert.ToDouble(XField.Text);
                Draw();
            }            catch (Exception ex)
            {

            }
        }

        private void YField_TextChanged(object sender, TextChangedEventArgs e)
        {
            try { 
                YSlider.Value = Convert.ToDouble(YField.Text);
                Draw();
            }           catch (Exception ex)
            {

            }
        }
    }
}