using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

Form screen = new Form();
Button createButton = new Button();

int screenWidth = 400;
int screenHeight = 400;
double screenMiddleX = screenWidth / 2;
double screenMiddleY = screenHeight / 2;
Bitmap painting = new Bitmap(400, 400);

double scalar = 1.0;
int maxRepetition = 100;

int uiX = 40;
int uiY = 420;

Label middenX = new Label();
middenX.Text = "midden X";
screen.Controls.Add(middenX);
middenX.Location = new Point(uiX, uiY);

TextBox middenXinput = new TextBox();
middenXinput.Text = "200";
screen.Controls.Add(middenXinput);
middenXinput.Location = new Point(uiX + 100, uiY);


Label middenY = new Label();
middenY.Text = "midden Y";
screen.Controls.Add(middenY);
middenY.Location = new Point(uiX, uiY + 20);

TextBox middenYinput = new TextBox();
middenYinput.Text = "200";
screen.Controls.Add(middenYinput);
middenYinput.Location = new Point(uiX + 100, uiY + 20);


Label schaal = new Label();
schaal.Text = "schaal";
screen.Controls.Add(schaal);
schaal.Location = new Point(uiX, uiY + 40);

TextBox schaalInput = new TextBox();
schaalInput.Text = "3";
screen.Controls.Add(schaalInput);
schaalInput.Location = new Point(uiX + 100, uiY + 40);


Label maxAantal = new Label();
maxAantal.Text = "max aantal";
screen.Controls.Add(maxAantal);
maxAantal.Location = new Point(uiX, uiY + 60);

TextBox maxAantalInput = new TextBox();
maxAantalInput.Text = "100";
screen.Controls.Add(maxAantalInput);
maxAantalInput.Location = new Point(uiX + 100, uiY + 60);


ComboBox kleur1Input = new ComboBox();
kleur1Input.Items.AddRange(new object[] {
    "Rood",
    "Groen",
    "Blauw",
    "Geel",
    "Paars", });
kleur1Input.SelectedIndex = 0;
kleur1Input.TabIndex = 5;
screen.Controls.Add(kleur1Input);
kleur1Input.Width = 50;
kleur1Input.Location = new Point(uiX + 250, uiY);

Label kleur1 = new Label();
kleur1.Text = "Kleur 1";
screen.Controls.Add(kleur1);
kleur1.Location = new Point(uiX + 200, uiY);


ComboBox kleur2Input = new ComboBox();
kleur2Input.Items.AddRange(new object[] {
    "Rood",
    "Groen",
    "Blauw",
    "Geel",
    "Paars", });
kleur2Input.SelectedIndex = 1;
kleur2Input.TabIndex = 5;
screen.Controls.Add(kleur2Input);
kleur2Input.Width = 50;
kleur2Input.Location = new Point(uiX + 250, uiY + 30);

Label kleur2 = new Label();
kleur2.Text = "Kleur 2";
screen.Controls.Add(kleur2);
kleur2.Location = new Point(uiX + 200, uiY + 30);


ComboBox presetInput = new ComboBox();
presetInput.Items.AddRange(new object[] {
    "none",
    "star",
    "seahorse",
    "invert", });
presetInput.SelectedIndex = 0;
presetInput.TabIndex = 4;
screen.Controls.Add(presetInput);
presetInput.Width = 50;
presetInput.Location = new Point(uiX + 250, uiY + 60);

Label preset = new Label();
preset.Text = "preset";
screen.Controls.Add(preset);
preset.Location = new Point(uiX + 200, uiY + 60);


Color getColorFromSelection(string colorName)
{
    return colorName switch
    {
        "Rood" => Color.Red,
        "Groen" => Color.Green,
        "Blauw" => Color.Blue,
        "Geel" => Color.Yellow,
        "Paars" => Color.Purple,
        _ => Color.Red
    };
}

void paintMandelbrot(object o, PaintEventArgs pea)
{
    Color selectedColor1 = getColorFromSelection((string)kleur1Input.SelectedItem);
    Color selectedColor2 = getColorFromSelection((string)kleur2Input.SelectedItem);
    for (int i = 0; i < screenWidth; i++)
    {
        for (int j = 0; j < screenHeight; j++)
        {
            double x = (((i  - screenMiddleX) / screenWidth) * scalar);
            double y = (((j  - screenMiddleY) / screenHeight) * scalar);

            int mandelGetal = calculateMandelGetal(x, y);
            double mandelColor = mandelGetal * 2.55;

            if (mandelGetal < 100)
            {
                int colorValue = (int)mandelColor;
                painting.SetPixel(i, j, Color.FromArgb(
                    selectedColor1.R * colorValue / 255 /(maxRepetition/100),
                    selectedColor1.G * colorValue / 255 / (maxRepetition / 100),
                    selectedColor1.B * colorValue / 255 / (maxRepetition / 100)
                ));
            } else  {
                int colorValue = (int)mandelColor;
                painting.SetPixel(i, j, Color.FromArgb(
                    selectedColor2.R * colorValue / 255 / (maxRepetition / 100),
                    selectedColor2.G * colorValue / 255 / (maxRepetition / 100),
                    selectedColor2.B * colorValue / 255 / (maxRepetition / 100)
                ));
            }
        }
    }
    Graphics gr = pea.Graphics;
    gr.DrawImage(painting, 0, 0);
}

void createWindow() {
    screen.ClientSize = new Size(screenWidth , screenHeight + 200);
    screen.Controls.Add(createButton);
    createButton.Text = "createButton";
    createButton.Location = new Point(40, 500);
}

int calculateMandelGetal(double x, double y)
{
    int counter = 0;
    double a = 0;
    double b = 0;

    double tempa = 0;
    while (Math.Sqrt(Math.Pow(a, 2) + Math.Pow(b, 2)) < 2 && counter < maxRepetition)
    {
        // make a temporary a so it doesnt mess with the second function
        tempa = a * a - b * b + x;
        b = 2 * a * b + y;
        a = tempa;
        counter++;  
    }
    return counter;
}

void clickHandler(object sender, EventArgs ea)
{
    Console.WriteLine(scalar.ToString());
    Console.WriteLine(screenMiddleX.ToString());
    Console.WriteLine(screenMiddleY.ToString());
    if (presetInput.SelectedItem == "none")
    {
        scalar = double.Parse(schaalInput.Text);
        maxRepetition = int.Parse(maxAantalInput.Text);
        screenMiddleX = double.Parse(middenXinput.Text);
        screenMiddleY = double.Parse(middenYinput.Text);
        screen.Invalidate();
    } else if (presetInput.SelectedItem == "star")
    {
        scalar = 0.03125;
        maxRepetition = 100;
        screenMiddleX = -5402;
        screenMiddleY = 4574;
        screen.Invalidate();
    } else if (presetInput.SelectedItem == "seahorse")
    {
        scalar = 0.046875;
        maxRepetition = 100;
        screenMiddleX = 656;
        screenMiddleY = -5436;
        screen.Invalidate();
    }
    else if (presetInput.SelectedItem == "invert")
    {
        scalar = 0.01171875;
        maxRepetition = 100;
        screenMiddleX = 43074;
        screenMiddleY = -12802;
        screen.Invalidate();
    }
}

void zoom(object sender, MouseEventArgs mea)
{
    if (mea.Button == MouseButtons.Left)
    {
        double oldScalar = 0.5;
        scalar = scalar * oldScalar;
        double scalarEvener = 1 + (1 - oldScalar);
        screenMiddleX = 200 - (mea.Location.X - screenMiddleX) * 2;
        screenMiddleY = 200 - (mea.Location.Y - screenMiddleY) * 2;
        screen.Invalidate();
    } else if (mea.Button == MouseButtons.Right)
    {
        double oldScalar = 2.0;
        scalar = scalar * oldScalar;
        double scalarEvener = 1 + (1 - oldScalar);
        screenMiddleX = 200 - (mea.Location.X - screenMiddleX) * 0.5;
        screenMiddleY = 200 - (mea.Location.Y - screenMiddleY) * 0.5;
        screen.Invalidate();
    }
}

void scrollZoom (object sender, MouseEventArgs mea)
{
    if (SystemInformation.MouseWheelScrollLines > 2)
    {
        scalar = scalar * 0.5;
        screenMiddleX = 200 - screenMiddleX * 2;
        screenMiddleY = 200 - screenMiddleY * 2;
        screen.Invalidate();
    }
}

createWindow();

screen.Paint += paintMandelbrot;
createButton.Click += clickHandler;
screen.MouseClick += zoom;
screen.MouseWheel += scrollZoom;

Application.Run(screen);


