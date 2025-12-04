using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

//create the screen button and bitmap
Form screen = new Form();
Button createButton = new Button();
Bitmap painting = new Bitmap(400, 400);
int screenWidth = 400;
int screenHeight = 400;

//define variables we use for different formulas all over our program
double scalar = 3.0;
int maxRepetition = 100;
double mandelBrotX = screenWidth / 2;
double mandelBrotY = screenHeight / 2;

//these are the pixel values where our user interface should begin
int uiX = 40;
int uiY = 420;


/* create all textboxes and dropdown menus needed and put thema at the bottom of the screen, 
 * it should be noted that these should be instances of 2 classes to avoid repetition of code,
 * but at the time of writing this code i had higher priorities before the deadline*/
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


//give the items in our dropdown menu the value of the color we want so that we can use them later 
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
    //get the colors chosen by the user
    Color selectedColor1 = getColorFromSelection((string)kleur1Input.SelectedItem);
    Color selectedColor2 = getColorFromSelection((string)kleur2Input.SelectedItem);

    //loop through every pixel on the screen with a nested for loop where i is the x xoordinate and j the y coordinate
    for (int i = 0; i < screenWidth; i++)
    {
        for (int j = 0; j < screenHeight; j++)
        {
            //adjust the values based on the given scale and what the center of the image should be
            double x = (((i  - mandelBrotX) / screenWidth) * scalar);
            double y = (((j  - mandelBrotY) / screenHeight) * scalar);

            int mandelGetal = calculateMandelGetal(x, y);
            //multiply the mandelgetal by 2.55 so a gradient of colors forms in the picture
            double mandelColor = mandelGetal * 2.55;

            //use one color for the inside of the mandelbrot and one for the edge and paint the pixels accordingly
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
    //draw the mandelbrot
    Graphics gr = pea.Graphics;
    gr.DrawImage(painting, 0, 0);
}

/*create the button and adjust the size of the screen, some values defined above could also be defined in this function,
 wich would arguably make more sense but my thought process was all over the place*/
void createWindow() {
    screen.ClientSize = new Size(screenWidth , screenHeight + 200);
    screen.Controls.Add(createButton);
    createButton.Text = "createButton";
    createButton.Location = new Point(40, 500);
}

//function to calculate a single mandelgetal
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

//when the button is clicked check if a preset was selected, if not use the values selected by the user
void clickHandler(object sender, EventArgs ea)
{
    if (presetInput.SelectedItem == "none")
    {
        scalar = double.Parse(schaalInput.Text);
        maxRepetition = int.Parse(maxAantalInput.Text);
        mandelBrotX = double.Parse(middenXinput.Text);
        mandelBrotY = double.Parse(middenYinput.Text);
    } else if (presetInput.SelectedItem == "star")
    {
        scalar = 0.03125;
        maxRepetition = 100;
        mandelBrotX = -5402;
        mandelBrotY = 4574;
    } else if (presetInput.SelectedItem == "seahorse")
    {
        scalar = 0.046875;
        maxRepetition = 100;
        mandelBrotX = 656;
        mandelBrotY = -5436;
    }
    else if (presetInput.SelectedItem == "invert")
    {
        scalar = 0.01171875;
        maxRepetition = 100;
        mandelBrotX = 43074;
        mandelBrotY = -12802;
    }
    screen.Invalidate();
}

/*when a mouseclick is detected zoom in for a left click and out for a right click. 
 the hardcoded scalars should not be adjusted as if this happens the function breaks for reasons unknown to me.
 we also adjust the middlepoint of the mandelbrot such that the clicked pixel appears in the middle of the screen*/
void clickZoom(object sender, MouseEventArgs mea)
{
    if (mea.Button == MouseButtons.Left)
    {
        double oldScalar = 0.5;
        scalar = scalar * oldScalar;
        double scalarEvener = 1 + (1 - oldScalar);
        mandelBrotX = 200 - (mea.Location.X - mandelBrotX) * 2;
        mandelBrotY = 200 - (mea.Location.Y - mandelBrotY) * 2;
    } else if (mea.Button == MouseButtons.Right)
    {
        double oldScalar = 2.0;
        scalar = scalar * oldScalar;
        double scalarEvener = 1 + (1 - oldScalar);
        mandelBrotX = 200 - (mea.Location.X - mandelBrotX) * 0.5;
        mandelBrotY = 200 - (mea.Location.Y - mandelBrotY) * 0.5;
    }
    screen.Invalidate();
}

// scale the mandelbrot and make up for it by scaling the position of the middle of the mandelbrot such that the center remains the same 
void scrollZoom (object sender, MouseEventArgs mea)
{
    if (SystemInformation.MouseWheelScrollLines > 2)
    {
        scalar = scalar * 0.5;
        mandelBrotX = mandelBrotX*2-200;
        mandelBrotY = mandelBrotY*2-200;
        screen.Invalidate();
    }
}

//call all functions and events needed and finally run the application
createWindow();
screen.Paint += paintMandelbrot;
createButton.Click += clickHandler;
screen.MouseClick += clickZoom;
screen.MouseWheel += scrollZoom;

Application.Run(screen);


