using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using Tekla.Structures;
using Tekla.Structures.Drawing;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;
using TSM = Tekla.Structures.Model;
using Tekla.Structures.Model.UI;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static Tekla.Structures.Model.BoltGroup;
using Color = System.Drawing.Color;
using Point = Tekla.Structures.Geometry3d.Point;

namespace MadresCeZ
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ConectarModelo();

            checkBoxTirantes1.Checked = true;

            List<Color> coresDisponiveis = new List<Color>
                        {
                            Color.Black,
                            Color.Gray,
                            Color.Red,
                            Color.Green,
                            Color.DarkBlue,
                            Color.FromArgb(64, 224, 208),
                            Color.Yellow,
                            Color.Purple,
                            Color.Brown,
                        };

            comboBoxCoresElos.DrawMode = DrawMode.OwnerDrawFixed;
            comboBoxCoresElos.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCoresElos.ItemHeight = 20;

            for (int i = 0; i < coresDisponiveis.Count; i++)
            {
                comboBoxCoresElos.Items.Add(coresDisponiveis[i]);  // Cada item é um Color
            }

            List<Color> coresDisponiveisMadre = new List<Color>
                        {
                            Color.Black,
                            Color.Gray,
                            Color.Red,
                            Color.Green,
                            Color.DarkBlue,
                            Color.FromArgb(64, 224, 208),
                            Color.Yellow,
                            Color.Purple,
                            Color.Brown,
                        };

            comboBoxCorMadre.DrawMode = DrawMode.OwnerDrawFixed;
            comboBoxCorMadre.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCorMadre.ItemHeight = 20;

            for (int i = 0; i < coresDisponiveisMadre.Count; i++)
            {
                comboBoxCorMadre.Items.Add(coresDisponiveisMadre[i]);  
            }

            comboBoxMadreCeZ.Items.AddRange(new string[]
            {
                    "C",
                    "Z",
            });

            comboBoxMadrePerfil.Items.AddRange(new string[]
            {
                    "C140X60X1.5",
                    "C140X60X1.8",
                    "C140X60X2",
                    "C140X65X2",
                    "C150X42X1.5",
                    "C170X60X1.5",
                    "C170X60X1.8",
                    "C170X60X2",
                    "C170X60X2.5",
                    "C170X60X3",
                    "C200X65X1.8",
                    "C200X65X2",
                    "C200X65X2.5",
                    "C200X65X3",
                    "C200X80X2",
                    "C200X80X2.5",
                    "C200X80X3",
                    "C220X65X2.5",
                    "C240X65X1.8",
                    "C240X65X2",
                    "C240X65X2.5",
                    "C240X65X3",
                    "C250X70X1.8",
                    "C250X70X2",
                    "C250X70X2.5",
                    "C250X70X3",
                    "C270X75X1.8",
                    "C270X75X2",
                    "C270X75X2.5",
                    "C270X75X3",
                    "C300X80X2",
                    "C300X80X2.5",
                    "C300X80X3"
            });

            ComboBoxBoltStandard.Items.AddRange(new string[]
            {                   
                    "EN-15048 (ISO4017)-8.8",
                    "EN-15048 (ISO4014)-10.9",
                    "EN-15048 (ISO4017)-10.9",
                    "EN-15048 (ISO4014)-8.8",
            });

            comboBoxMaterialMadrese.Items.AddRange(new string[]
            {
                    "S280",
                    "S320",
                    "S350",
            });

            comboBoxMaterialMadre.Items.AddRange(new string[]
           { 
                    "S280GDZ100.3,1",
                    "S280GDZ140.2,2",
                    "S280GDZ140.3,1",
                    "S280GDZ200.2,2",
                    "S280GDZ200.3,1",
                    "S280GDZ225.2,2",
                    "S280GDZ225.3,1",
                    "S280GDZ275.2,2",
                    "S280GDZ275.3,1",
                    "S280GDZM175.2,2",
                    "S280GDZM175.3,1",
                    "S280GDZM250.2,2",
                    "S280GDZM250.3,1",
                    "S280GDZM310.2,2",
                    "S280GDZM310.3,1",
           });

            comboBoxMaterialElo.Items.AddRange(new string[]
          {
                    "S275J0.2,2",
                    "S275J0.3,1",
                    "S275J0H.2,2",
                    "S275J0H.3,1",
                    "S275J2.2,2",
                    "S275J2.3,1",
                    "S275J2H.2,2",
                    "S275J2H.3,1",
                    "S275JR.2,2",
                    "S275JR.3,1",
          });

            comboBoxCoresElos.SelectedIndex = 0;
            comboBoxCorMadre.SelectedIndex = 1;
            comboBoxMadreCeZ.SelectedIndex = 0;
            comboBoxMadrePerfil.SelectedIndex = 2;
            ComboBoxBoltStandard.SelectedIndex = 0;
            comboBoxMaterialMadrese.SelectedIndex = 0;
            comboBoxMaterialMadre.SelectedIndex = 4;
            comboBoxMaterialElo.SelectedIndex = 8;
            comboBoxCoresElos.SelectedIndex = 4;
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            if (this.MaximumSize.Width == 1150)
            {
                this.MaximumSize = new System.Drawing.Size(745, 580);
                this.Size = new System.Drawing.Size(745, 580); 
                pictureBox2.Location = new System.Drawing.Point(655, 0);
                guna2ImageButton1.Visible = false;
            }
            else
            {
                this.MaximumSize = new System.Drawing.Size(1150, 580);
                this.Size = new System.Drawing.Size(1150, 580);
                pictureBox2.Location = new System.Drawing.Point(1035, 0);
                guna2ImageButton1.Visible = false;
            }
        }

        private void guna2ImageButton2_Click(object sender, EventArgs e)
        {
            if (this.MaximumSize.Width == 745)
            {
                this.MaximumSize = new System.Drawing.Size(1150, 580);
                this.Size = new System.Drawing.Size(1150, 580);
                pictureBox2.Location = new System.Drawing.Point(1035, 0);
                guna2ImageButton1.Visible = true;
            }
            else
            {
                this.MaximumSize = new System.Drawing.Size(745, 580);
                this.Size = new System.Drawing.Size(745, 580);
                pictureBox2.Location = new System.Drawing.Point(655, 0);
                guna2ImageButton1.Visible = true;
            }
        }

        private void comboBoxCoresElos_DrawItem_1(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var combo = (System.Windows.Forms.ComboBox)sender;
            var cor = (Color)combo.Items[e.Index];

            e.DrawBackground();
            using (Brush brush = new SolidBrush(cor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds.Left + 2, e.Bounds.Top + 2, 30, e.Bounds.Height - 4);
                e.Graphics.DrawRectangle(Pens.Black, e.Bounds.Left + 2, e.Bounds.Top + 2, 30, e.Bounds.Height - 4);
            }

            using (Brush textBrush = new SolidBrush(e.ForeColor))
            {
                e.Graphics.DrawString(e.Index.ToString(), e.Font, textBrush, e.Bounds.Left + 38, e.Bounds.Top + 2);
            }

            e.DrawFocusRectangle();
        }

        private void comboBoxCorMadre_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var combo = (System.Windows.Forms.ComboBox)sender;
            var cor = (Color)combo.Items[e.Index];

            e.DrawBackground();
            using (Brush brush = new SolidBrush(cor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds.Left + 2, e.Bounds.Top + 2, 30, e.Bounds.Height - 4);
                e.Graphics.DrawRectangle(Pens.Black, e.Bounds.Left + 2, e.Bounds.Top + 2, 30, e.Bounds.Height - 4);
            }

            using (Brush textBrush = new SolidBrush(e.ForeColor))
            {
                e.Graphics.DrawString(e.Index.ToString(), e.Font, textBrush, e.Bounds.Left + 38, e.Bounds.Top + 2);
            }

            e.DrawFocusRectangle();
        }

        private void comboBoxMadreCeZ_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxMadrePerfil.Items.Clear();

            if (comboBoxMadreCeZ.SelectedIndex == 0)
            {
                comboBoxMadrePerfil.Items.AddRange(new string[]
                {
                 "C140X60X1.5",
                 "C140X60X1.8",
                 "C140X60X2",
                 "C140X65X2",
                 "C150X42X1.5",
                 "C170X60X1.5",
                 "C170X60X1.8",
                 "C170X60X2",
                 "C170X60X2.5",
                 "C170X60X3",
                 "C200X65X1.8",
                 "C200X65X2",
                 "C200X65X2.5",
                 "C200X65X3",
                 "C200X80X2",
                 "C200X80X2.5",
                 "C200X80X3",
                 "C220X65X2.5",
                 "C240X65X1.8",
                 "C240X65X2",
                 "C240X65X2.5",
                 "C240X65X3",
                 "C250X70X1.8",
                 "C250X70X2",
                 "C250X70X2.5",
                 "C250X70X3",
                 "C270X75X1.8",
                 "C270X75X2",
                 "C270X75X2.5",
                 "C270X75X3",
                 "C300X80X2",
                 "C300X80X2.5",
                 "C300X80X3"
                });
            }
            else if (comboBoxMadreCeZ.SelectedIndex == 1)
            {
                comboBoxMadrePerfil.Items.AddRange(new string[]
                {
                 "Z140X60X1.5",
                 "Z140X60X1.8",
                 "Z140X60X2",
                 "Z140X65X2",
                 "Z150X55X2.5",
                 "Z170X60X1.5",
                 "Z170X60X1.8",
                 "Z170X60X2",
                 "Z170X60X2.5",
                 "Z170X60X3",
                 "Z200X65X1.8",
                 "Z200X65X2",
                 "Z200X65X2.5",
                 "Z200X65X3",
                 "Z200X80X2",
                 "Z240X65X1.8",
                 "Z240X65X2",
                 "Z240X65X2.5",
                 "Z240X65X3",
                 "Z250X70X2",
                 "Z250X70X2.5",
                 "Z250X70X3",
                 "Z270X75X1.8",
                 "Z270X75X2",
                 "Z270X75X2.5",
                 "Z270X75X3",
                 "Z300X80X2",
                 "Z300X80X2.5",
                 "Z300X80X3"
                });
            }

            comboBoxMadrePerfil.SelectedIndex = 2;
        }

        private void comboBoxMaterialMadrese_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxMaterialMadre.Items.Clear();

            if (comboBoxMaterialMadrese.SelectedIndex == 0)
            {
                comboBoxMaterialMadre.Items.AddRange(new string[]
                {
                 "S280GDZ100.3,1",
                 "S280GDZ140.2,2",
                 "S280GDZ140.3,1",
                 "S280GDZ200.2,2",
                 "S280GDZ200.3,1",
                 "S280GDZ225.2,2",
                 "S280GDZ225.3,1",
                 "S280GDZ275.2,2",
                 "S280GDZ275.3,1",
                 "S280GDZM175.2,2",
                 "S280GDZM175.3,1",
                 "S280GDZM250.2,2",
                 "S280GDZM250.3,1",
                 "S280GDZM310.2,2",
                 "S280GDZM310.3,1",

                });
            }
            else if (comboBoxMaterialMadrese.SelectedIndex == 1)
            {
                comboBoxMaterialMadre.Items.AddRange(new string[]
                {
                 "S320GDZ100.2,2",
                 "S320GDZ100.3,1",
                 "S320GDZ140.2,2",
                 "S320GDZ140.3,1",
                 "S320GDZ200.2,2",
                 "S320GDZ200.3,1",
                 "S320GDZ225.2,2",
                 "S320GDZ225.3,1",
                 "S320GDZ275.2,2",
                 "S320GDZ275.3,1",

                });
            }
            else if (comboBoxMaterialMadrese.SelectedIndex == 2)
            {
                comboBoxMaterialMadre.Items.AddRange(new string[]
                {
                 "S350GDZ200.2,2",
                 "S350GDZ200.3,1",
                 "S350GDZ275.2,2",
                 "S350GDZ275.3,1",

                });
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            SetCustomUCSFromBeam(); //Reposicionar o UCS para a Viga

            if (!checkBoxInvertido.Checked)
            {
                if (comboBoxMadreCeZ.SelectedIndex == 0)
                {
                    ExecuteMacroC();

                }
                else
                {
                    ExecuteMacroZ();
                }
            }
            else
            {
                if (comboBoxMadreCeZ.SelectedIndex == 0)
                {
                    ExecuteMacroC2();
                }
                else
                {
                    ExecuteMacroZ2();
                }
            }

            ResetToGlobalUCS(); //Reposicionar o UCS para o Global
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            UnirMadres();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            CriarTiranteComPolyBeam();
        }

        private void checkBoxTirantes1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxTirantes1.Checked)
            {
                checkBoxTirantes2.Checked = false;
                checkBoxTirantes3.Checked = false;
                checkBoxTirantes4.Checked = false;
            }
        }

        private void checkBoxTirantes2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxTirantes2.Checked)
            {
                checkBoxTirantes1.Checked = false;
                checkBoxTirantes3.Checked = false;
                checkBoxTirantes4.Checked = false;
            }
        }

        private void checkBoxTirantes3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxTirantes3.Checked)
            {
                checkBoxTirantes1.Checked = false;
                checkBoxTirantes2.Checked = false;
                checkBoxTirantes4.Checked = false;
            }
        }

        private void checkBoxTirantes4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxTirantes4.Checked)
            {
                checkBoxTirantes1.Checked = false;
                checkBoxTirantes2.Checked = false;
                checkBoxTirantes3.Checked = false;
            }
        }

        private void ConectarModelo()
        {
            var myModel = new Model();
            if (myModel.GetConnectionStatus())
            {
                Obra.Visible = true;
                label1.Visible = true;
                label21.Visible = true;
                label20.Visible = true;
                label1.Text = myModel.GetProjectInfo().ProjectNumber;
                label21.Text = myModel.GetProjectInfo().Name;
                labelinformacao.Text = "Conectado ao modelo Tekla com sucesso !";
            }
            else
            {
                Obra.Visible = true;
                label1.Visible = true;
                label21.Visible = true;
                label20.Visible = true;
                label1.Text = myModel.GetProjectInfo().ProjectNumber;
                label21.Text = myModel.GetProjectInfo().Name;
                labelinformacao.Text = "Erro ao Conectar ao modelo do Tekla !";

            }
        }
               
        private void SetCustomUCSFromBeam()
        {
            try
            {
                Model model = new Model();
                Picker picker = new Picker();
                Tekla.Structures.Model.ModelObject pickedObject = picker.PickObject(Picker.PickObjectEnum.PICK_ONE_OBJECT, "Selecione uma viga para dar o UCS");
                Beam beam = pickedObject as Beam;

                if (beam == null)
                {
                    labelinformacao.Text = ("O objeto selecionado não é uma viga.");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("O objeto selecionado não é uma viga.");
                    return;
                }

                Point pontoBase = picker.PickPoint("Selecione o ponto de referência sobre a viga selecionada");
                Vector eixoY = new Vector(beam.EndPoint - beam.StartPoint).GetNormal(); 
                Vector eixoZ = new Vector(0, 0, 1); 
                Vector eixoX = Vector.Cross(eixoY, eixoZ).GetNormal();
                eixoZ = Vector.Cross(eixoX, eixoY).GetNormal();
                CoordinateSystem ucs = new CoordinateSystem(pontoBase, eixoX, eixoY);
                model.GetWorkPlaneHandler().SetCurrentTransformationPlane(new TransformationPlane(ucs));
                model.CommitChanges();                               
            }
            catch (Exception ex)
            {
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro!!");
                labelinformacao.Text = ("Erro: " + ex.Message + "por Favor , Tente Novamente!");
            }
        }

        private void ResetToGlobalUCS()
        {
            try
            {
                Model model = new Model();
                model.GetWorkPlaneHandler().SetCurrentTransformationPlane(new TransformationPlane());
                model.CommitChanges();
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ("Erro ao reposicionar UCS: " + ex.Message + "por Favor , Tente Novamente!");
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////// Normal //////////////////////////////////////////////////////////////////////////////////////

        ////////////////////////////////////////////////////////////////////////////////////////// Madres em C Costas //////////////////////////////////////////////////////////////////////////////////////

        private void ExecuteMacroC()
        {
            string perfilmadre = comboBoxMadrePerfil.SelectedItem?.ToString();
            int LarguraChapa = 0;
            double afastamento = Convert.ToDouble(numericUpDownAfastamento.Value) / 2;
            Color corSelecionada = (Color)comboBoxCoresElos.SelectedItem;
            string MaterialElo = comboBoxMaterialElo.SelectedItem?.ToString();
            Color corSelecionadaMadre = (Color)comboBoxCorMadre.SelectedItem;

            string MaterialMadre = comboBoxMaterialMadre.SelectedItem?.ToString();
            int boltSize = 12;
            string Chapatipo = "";

            int TamExtraComp = 28;
            int TamExtraComp2 = 0;

            int TamExtraAltura1 = 0;
            int TamExtraAltura2 = 0;
            int TamExtraAltura3 = 0;

            string corSelecionadaReal = null;

            if (corSelecionada == Color.Black)
            {
                corSelecionadaReal = "0";
            }
            else if (corSelecionada == Color.Gray)
            {
                corSelecionadaReal = "1";
            }
            else if (corSelecionada == Color.Brown)
            {
                corSelecionadaReal = "2";
            }
            else if (corSelecionada == Color.Green)
            {
                corSelecionadaReal = "3";
            }
            else if (corSelecionada == Color.DarkBlue)
            {
                corSelecionadaReal = "4";
            }
            else if (corSelecionada == Color.FromArgb(64, 224, 208))
            {
                corSelecionadaReal = "5";
            }
            else if (corSelecionada == Color.Yellow)
            {
                corSelecionadaReal = "6";
            }
            else if (corSelecionada == Color.Purple)
            {
                corSelecionadaReal = "7";
            }
            else if (corSelecionada == Color.Brown)
            {
                corSelecionadaReal = "8";
            }

            string corSelecionadaRealMadre = null;

            if (corSelecionadaMadre == Color.Black)
            {
                corSelecionadaRealMadre = "0";
            }
            else if (corSelecionadaMadre == Color.Gray)
            {
                corSelecionadaRealMadre = "1";
            }
            else if (corSelecionadaMadre == Color.Brown)
            {
                corSelecionadaRealMadre = "2";
            }
            else if (corSelecionadaMadre == Color.Green)
            {
                corSelecionadaRealMadre = "3";
            }
            else if (corSelecionadaMadre == Color.DarkBlue)
            {
                corSelecionadaRealMadre = "4";
            }
            else if (corSelecionadaMadre == Color.FromArgb(64, 224, 208))
            {
                corSelecionadaRealMadre = "5";
            }
            else if (corSelecionadaMadre == Color.Yellow)
            {
                corSelecionadaRealMadre = "6";
            }
            else if (corSelecionadaMadre == Color.Purple)
            {
                corSelecionadaRealMadre = "7";
            }
            else if (corSelecionadaMadre == Color.Brown)
            {
                corSelecionadaRealMadre = "8";
            }

            if (perfilmadre.StartsWith("C140") || perfilmadre.StartsWith("Z140"))
            {
                Chapatipo = "Tipo 1";
                TamExtraAltura3 = 34;
                LarguraChapa = 6;
            }
            else if (perfilmadre.StartsWith("C170") || perfilmadre.StartsWith("Z170"))
            {
                Chapatipo = "Tipo 1";
                TamExtraAltura3 = 49;
                LarguraChapa = 6;
            }
            else if (perfilmadre.StartsWith("C200") || perfilmadre.StartsWith("Z200"))
            {
                Chapatipo = "Tipo 1";
                TamExtraAltura3 = 64;
                LarguraChapa = 6;
            }
            else if (perfilmadre.StartsWith("C240") || perfilmadre.StartsWith("Z240"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 60;
                LarguraChapa = 8;
            }
            else if (perfilmadre.StartsWith("C250") || perfilmadre.StartsWith("Z250"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 60;
                LarguraChapa = 8;
            }
            else if (perfilmadre.StartsWith("C270") || perfilmadre.StartsWith("Z270"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 75;
                LarguraChapa = 8;
            }
            else if (perfilmadre.StartsWith("C300") || perfilmadre.StartsWith("Z300"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 90;
                LarguraChapa = 8;
            }

            if (Chapatipo == "Tipo 1")
            {
                TamExtraComp2 = 55;
                TamExtraAltura1 = 29;
                TamExtraAltura2 = 72;

            }
            else if (Chapatipo == "Tipo 2")
            {
                TamExtraComp2 = 65;
                TamExtraAltura1 = 50;
                TamExtraAltura2 = 120;
            }

            int chapacomp = TamExtraComp + TamExtraComp2 + TamExtraComp;
            double deslocamentoZ = TamExtraAltura1 + TamExtraAltura2 + TamExtraAltura3;
            double deslocamentoY = 60;

            var myModel = new Model();

            label3.Text = TamExtraAltura1.ToString();
            label4.Text = TamExtraAltura2.ToString();
            label5.Text = TamExtraAltura3.ToString();
            label9.Text = deslocamentoZ.ToString();
            label12.Text = TamExtraComp2.ToString();
            label14.Text = LarguraChapa.ToString();
            label15.Text = Chapatipo;
            label16.Text = chapacomp.ToString();

            label9.Visible = true;
            CHA.Visible = true;
            esterisco.Visible = true;

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = "Falha ao conectar ao modelo Tekla Structures.";
                return;
            }

            try
            {
                var picker = new Picker();
                labelinformacao.Text = "Selecione as vigas para as Madres.";
                var selectedObjects = picker.PickObjects(Picker.PickObjectsEnum.PICK_N_OBJECTS, "Selecione as vigas para as Madres.");

                if (selectedObjects.GetSize() == 0)
                {
                    labelinformacao.Text = "Nenhuma viga foi selecionada!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Nenhuma viga foi selecionada!");

                    return;
                }

                var selectedBeams = new List<Beam>();

                while (selectedObjects.MoveNext())
                {
                    if (selectedObjects.Current is Beam beam)
                        selectedBeams.Add(beam);
                }
                labelinformacao.Text = "Selecione o ponto de referência na primeira Viga selecionada.";
                Point pontoReferencia = picker.PickPoint("Selecione o ponto de referência na primeira Viga selecionada.");                               

                var points = selectedBeams.Select(beam =>
                {
                    var centro = GetCenterPointC(beam);
                    return new Point(centro.X, pontoReferencia.Y, pontoReferencia.Z);
                }).ToList();

                if (points.Count < 2)
                {
                    labelinformacao.Text = "Pontos insuficientes!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Pontos insuficientes!");

                    return;
                }

                var elementosCriados = new List<(Point BasePoint, PolyBeam Chapa, Beam VigaCriada, Beam VigaSelecionada)>();

                for (int i = 0; i < points.Count - 1; i++)
                {
                    var currentPoint = points[i];
                    var nextPoint = points[i + 1];

                    double dxStart = 0;
                    double dxEnd = 0;
                    int total = points.Count;

                    if (total == 2)
                    {
                        dxStart = -Convert.ToDouble(numericUpDownafastamentoEsq.Value);
                        dxEnd = Convert.ToDouble(numericUpDownafastamentoDto.Value);
                    }
                    else if (i == 0)
                    {
                        dxStart = -Convert.ToDouble(numericUpDownafastamentoEsq.Value);
                        dxEnd = -afastamento;
                    }
                    else if (i == total - 2)
                    {
                        dxStart = afastamento;
                        dxEnd = Convert.ToDouble(numericUpDownafastamentoDto.Value);
                    }
                    else
                    {
                        dxStart = afastamento;
                        dxEnd = -afastamento;
                    }

                    var vigaCriada = CreateProfileBetweenPointsC(currentPoint, nextPoint, perfilmadre, MaterialMadre, corSelecionadaRealMadre, dxStart, dxEnd);
                    var chapa = CreatePolyBeamPlateC(currentPoint, deslocamentoZ, deslocamentoY, chapacomp, LarguraChapa, corSelecionadaReal, MaterialElo);
                    var vigaSelecionadaObj = selectedBeams[i];

                    if (vigaCriada != null && chapa != null && vigaSelecionadaObj != null)
                    {
                        CreateBoltPlateVigaC(chapa, vigaSelecionadaObj, deslocamentoZ, deslocamentoY, deslocamentoY / 2, deslocamentoY / 2, 50, boltSize);
                        GroupElementsC(chapa, vigaSelecionadaObj);
                        elementosCriados.Add((currentPoint, chapa, vigaCriada, vigaSelecionadaObj));
                    }
                }

                var ultimaMadreReal = elementosCriados.Last().VigaCriada;
                var ultimaVigaSelecionada = selectedBeams.LastOrDefault();
                var chapaUltima = CreatePolyBeamPlateC(points.Last(), deslocamentoZ, deslocamentoY, chapacomp, LarguraChapa, corSelecionadaReal, MaterialElo);

                if (chapaUltima != null && ultimaVigaSelecionada != null)
                {
                    CreateBoltPlateVigaC(
                        chapaUltima,
                        ultimaVigaSelecionada,
                        deslocamentoZ,
                        deslocamentoY,
                        deslocamentoY / 2,
                        deslocamentoY / 2,
                        50,
                        boltSize
                    );
                    GroupElementsC(chapaUltima, ultimaVigaSelecionada);
                    elementosCriados.Add((points.Last(), chapaUltima, ultimaMadreReal, ultimaVigaSelecionada));
                }

                var primeiraMadre = elementosCriados.First().VigaCriada;

                for (int i = 0; i < elementosCriados.Count; i++)
                {
                    var elemento = elementosCriados[i];

                    double dxstartbolt = TamExtraAltura1;
                    double dxendbolt = TamExtraAltura1;
                    double distanciaentrefurosx = TamExtraAltura2;
                    double dzstartbolt = 0;
                    double dzendbolt = 0;
                    int distanciaentrefurosy = 0;

                    bool isFirst = (i == 0);
                    bool isLast = (i == elementosCriados.Count - 1);

                    if (isFirst)
                    {
                        distanciaentrefurosy = TamExtraComp2;
                        CreateBoltsPlateVigaLeftC(elemento.Chapa, primeiraMadre, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsC(elemento.Chapa, primeiraMadre);
                    }
                    else if (isLast)
                    {
                        distanciaentrefurosy = TamExtraComp2;
                        CreateBoltsPlateVigaRightC(elemento.Chapa, ultimaMadreReal, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsC(elemento.Chapa, ultimaMadreReal);
                    }
                    else
                    {
                        distanciaentrefurosy = 0;
                        dzstartbolt = (double)TamExtraComp2 / 2;
                        dzendbolt = (double)TamExtraComp2 / 2;

                        var madreEsquerda = elementosCriados[i - 1].VigaCriada;
                        var madreDireita = elementosCriados[i].VigaCriada;

                        CreateBoltsPlateVigaLeftC(elemento.Chapa, madreEsquerda, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsC(elemento.Chapa, madreEsquerda);

                        CreateBoltsPlateVigaRightC(elemento.Chapa, madreDireita, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsC(elemento.Chapa, madreDireita);
                    }
                }

                myModel.CommitChanges();
                labelinformacao.Text = "Componentes inseridos com sucesso!";
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Componentes inseridos com sucesso!");

            }
            catch (Exception ex)
            {
                labelinformacao.Text = ("Erro: " + ex.Message + " Por Favor , Tente Novamente!");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro por Favor , Tente Novamente!");
            }
        }

        private Point GetCenterPointC(Beam beam)
        {
            var start = beam.StartPoint;
            var end = beam.EndPoint;

            return new Point(
                (start.X + end.X) / 2.0,
                (start.Y + end.Y) / 2.0,
                (start.Z + end.Z) / 2.0
            );
        }       

        private Beam CreateProfileBetweenPointsC(Point startPoint, Point endPoint, string profileString, string MaterialMadre, string corSelecionadaRealMadre, double dxStart, double dxEnd)
        {
            try
            {
                var beam = new Beam
                {
                    StartPoint = startPoint,
                    EndPoint = endPoint,
                    Profile = { ProfileString = profileString },
                    Material = { MaterialString = MaterialMadre },
                    Class = corSelecionadaRealMadre,
                    Name = "Madre C",
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.LEFT,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.FRONT
                    },
                    StartPointOffset = new Offset { Dx = dxStart },
                    EndPointOffset = new Offset { Dx = dxEnd }
                };

                if (beam.Insert())
                    return beam;

                labelinformacao.Text = "Falha ao inserir as Madres criada.";
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Falha ao inserir a viga criada.");
                return null;
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar as Madres!  {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar as Madres!");
                return null;
            }
        }

        private PolyBeam CreatePolyBeamPlateC(Point startPoint, double deslocamentoZ, double deslocamentoY, int chapacomp, int LarguraChapa, string corSelecionadaReal, string MaterialElo)
        {

            try
            {
                var polyBeam = new PolyBeam
                {
                    Profile = new Profile { ProfileString = $"CHA{LarguraChapa}*{chapacomp}" },
                    Material = new Material { MaterialString = MaterialElo },
                    Class = corSelecionadaReal,
                    Name = "Elo",
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.LEFT,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    }
                };

                polyBeam.Contour.ContourPoints.Add(new ContourPoint(new Point(startPoint.X, startPoint.Y, startPoint.Z + deslocamentoZ), null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(startPoint, null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(new Point(startPoint.X, startPoint.Y + deslocamentoY, startPoint.Z), null));

                if (polyBeam.Insert())
                    return polyBeam;

                labelinformacao.Text = "Erro ao inserir os Elos!";
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir os Elos!");
                return null;
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao inserir os Elos! {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir os Elos!");
                return null;
            }
        }

        private void CreateBoltPlateVigaC(PolyBeam polyBeam, Beam beam, double deslocamentoZ, double deslocamentoY, double dxstartbolt, double dxendbolt, double distanciaentrefuros, double boltSize)
        {
            var myModel = new Model();

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = ("Falha ao conectar ao modelo Tekla Structures.");
                return;
            }

            try
            {
                if (polyBeam.Contour.ContourPoints.Count < 2)
                {
                    labelinformacao.Text = ("Os Elos não possui pontos suficientes para criar parafusos entre a viga e elo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Os Elos não possui pontos suficientes para criar parafusos entre a viga e elo!");
                    return;
                }

                var startPoint = (ContourPoint)polyBeam.Contour.ContourPoints[0];
                var endPoint = (ContourPoint)polyBeam.Contour.ContourPoints[polyBeam.Contour.ContourPoints.Count - 1];

                var boltArray = new BoltArray
                {
                    PartToBoltTo = beam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = true,
                    Washer1 = true,
                    Washer2 = true,
                    Nut1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.FRONT,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray.FirstPosition = new Point(startPoint.X , startPoint.Y, startPoint.Z - deslocamentoZ);
                boltArray.SecondPosition = new Point(endPoint.X , endPoint.Y , endPoint.Z);

                boltArray.StartPointOffset.Dx = dxstartbolt;
                boltArray.EndPointOffset.Dx = dxendbolt;              

                boltArray.AddBoltDistX(0); 
                boltArray.AddBoltDistY(distanciaentrefuros);

                boltArray.Hole1 = true; 
                boltArray.SlottedHoleX = 14; 
                boltArray.SlottedHoleY = 0; 

                if (!boltArray.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir parafusos entre a viga e elo!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir parafusos entre a viga e elo");
                }               

                myModel.CommitChanges();
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar parafusos entre a viga e elo: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar parafusos entre a viga e elo!");
            }
        }
        
        private void CreateBoltsPlateVigaLeftC(PolyBeam polyBeam, Beam beam, double deslocamentoZ, double deslocamentoY, double dxstartbolt, double dxendbolt, double dzstartbolt , double dzendbolt, double distanciaentrefurosx, int distanciaentrefurosy, double boltSize)
        {
            var myModel = new Model();

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = "Falha ao conectar ao modelo Tekla Structures.";
                return;
            }

            try
            {
                if (polyBeam.Contour.ContourPoints.Count < 2)
                {
                    labelinformacao.Text = ("Os Elos não possui pontos suficientes para criar parafusos do Lado Esquerdo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Os Elos não possui pontos suficientes para criar parafusos do Lado Esquerdo!");
                    return;
                }

                var startPoint = (ContourPoint)polyBeam.Contour.ContourPoints[0];
                var endPoint = (ContourPoint)polyBeam.Contour.ContourPoints[polyBeam.Contour.ContourPoints.Count - 1];

                var boltArray = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",  
                    Bolt = true,
                    Washer1 = true,
                    Nut1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray.FirstPosition = new Point(startPoint.X , startPoint.Y, startPoint.Z);
                boltArray.SecondPosition = new Point(endPoint.X , endPoint.Y - deslocamentoY, endPoint.Z);

                boltArray.StartPointOffset.Dx = dxstartbolt;
                boltArray.EndPointOffset.Dx = dxendbolt;

                boltArray.StartPointOffset.Dz = dzstartbolt;
                boltArray.EndPointOffset.Dz = dzendbolt;

                boltArray.AddBoltDistX(distanciaentrefurosx);
                boltArray.AddBoltDistY(distanciaentrefurosy);

                boltArray.Hole1 = true;
                boltArray.Hole2 = true;
                boltArray.Hole3 = true;
                boltArray.Hole4 = true;
                boltArray.Hole5 = true;
                boltArray.HoleType = BoltHoleTypeEnum.HOLE_TYPE_NO_HOLE;

                if (!boltArray.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir parafusos do Lado Esquerdo da (Madre / Elo).";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir parafusos  do Lado Esquerdo da (Madre / Elo).");
                }

                var boltArray2 = new BoltArray
                {
                    PartToBoltTo = beam,
                    PartToBeBolted = beam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray2.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray2.SecondPosition = new Point(endPoint.X, endPoint.Y - deslocamentoY, endPoint.Z);

                boltArray2.StartPointOffset.Dx = dxstartbolt;
                boltArray2.EndPointOffset.Dx = dxendbolt;

                boltArray2.StartPointOffset.Dz = dzstartbolt;
                boltArray2.EndPointOffset.Dz = dzendbolt;


                boltArray2.AddBoltDistX(distanciaentrefurosx);
                boltArray2.AddBoltDistY(distanciaentrefurosy);

                boltArray2.Hole1 = true;
                boltArray2.SlottedHoleX = 0;
                boltArray2.SlottedHoleY = 14;


                if (!boltArray2.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir furos do Lado Esquerdo da Madre!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Esquerdo da Madre!");
                }

                var boltArray3 = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray3.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray3.SecondPosition = new Point(endPoint.X, endPoint.Y - deslocamentoY, endPoint.Z);

                boltArray3.StartPointOffset.Dx = dxstartbolt;
                boltArray3.EndPointOffset.Dx = dxendbolt;

                boltArray3.StartPointOffset.Dz = dzstartbolt;
                boltArray3.EndPointOffset.Dz = dzendbolt;

                boltArray3.AddBoltDistX(distanciaentrefurosx);
                boltArray3.AddBoltDistY(distanciaentrefurosy);

                boltArray3.Hole1 = true;
                boltArray3.SlottedHoleX = 14;
                boltArray3.SlottedHoleY = 0;

                if (!boltArray3.Insert())
                {
                    labelinformacao.Text = ("Erro ao inserir furos do Lado Esquerdo do Elo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Esquerdo do Elo!");
                }

                myModel.CommitChanges();
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar todos os parafusos do Lado Esquerdo dos Elos: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar todos os parafusos do Lado Esquerdo dos Elos!");
            }
        }

        private void CreateBoltsPlateVigaRightC(PolyBeam polyBeam, Beam beam, double deslocamentoZ, double deslocamentoY, double dxstartbolt, double dxendbolt, double dzstartbolt, double dzendbolt, double distanciaentrefurosx, int distanciaentrefurosy, double boltSize)
        {
            var myModel = new Model();

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = ("Falha ao conectar ao modelo Tekla Structures.");
                return;
            }

            try
            {
                if (polyBeam.Contour.ContourPoints.Count < 2)
                {
                    labelinformacao.Text = ("Os Elos não possui pontos suficientes para criar parafusos do Lado Direito!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Os Elos não possui pontos suficientes para criar parafusos do Lado Direito!");
                    return;
                }

                var startPoint = (ContourPoint)polyBeam.Contour.ContourPoints[0];
                var endPoint = (ContourPoint)polyBeam.Contour.ContourPoints[polyBeam.Contour.ContourPoints.Count - 1];

                var boltArray = new BoltArray
                {
                    PartToBoltTo = polyBeam,               
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = true,
                    Washer1 = true,
                    Nut1 = true,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray.SecondPosition = new Point(endPoint.X, endPoint.Y - deslocamentoY, endPoint.Z);

                boltArray.StartPointOffset.Dx = dxstartbolt;
                boltArray.EndPointOffset.Dx = dxendbolt;

                boltArray.StartPointOffset.Dz = -dzstartbolt;
                boltArray.EndPointOffset.Dz = -dzendbolt;
                
                boltArray.AddBoltDistX(distanciaentrefurosx);
                boltArray.AddBoltDistY(distanciaentrefurosy);

                boltArray.Hole1 = true;
                boltArray.Hole2 = true;
                boltArray.Hole3 = true;
                boltArray.Hole4 = true;
                boltArray.Hole5 = true;
                boltArray.HoleType = BoltHoleTypeEnum.HOLE_TYPE_NO_HOLE;

                if (!boltArray.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir parafusos do Lado Direito (Madre / Elo).";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir parafusos do Lado Direito (Madre / Elo).");
                }

                var boltArray2 = new BoltArray
                {
                    PartToBoltTo = beam,
                    PartToBeBolted = beam,
                    BoltSize = boltSize,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Tolerance = 2.0,
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray2.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray2.SecondPosition = new Point(endPoint.X, endPoint.Y - deslocamentoY, endPoint.Z);

                boltArray2.StartPointOffset.Dx = dxstartbolt;
                boltArray2.EndPointOffset.Dx = dxendbolt;

                boltArray2.StartPointOffset.Dz = -dzstartbolt;
                boltArray2.EndPointOffset.Dz = -dzendbolt;

                boltArray2.AddBoltDistX(distanciaentrefurosx);
                boltArray2.AddBoltDistY(distanciaentrefurosy);

                boltArray2.SlottedHoleX = 0;
                boltArray2.SlottedHoleY = 14;

                if (!boltArray2.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir furos do Lado Direito da Madre!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Direito da Madre!");
                }
                var boltArray3 = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray3.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray3.SecondPosition = new Point(endPoint.X, endPoint.Y - deslocamentoY, endPoint.Z);

                boltArray3.StartPointOffset.Dx = dxstartbolt;
                boltArray3.EndPointOffset.Dx = dxendbolt;

                boltArray3.StartPointOffset.Dz = -dzstartbolt;
                boltArray3.EndPointOffset.Dz = -dzendbolt;


                boltArray3.AddBoltDistX(distanciaentrefurosx);
                boltArray3.AddBoltDistY(distanciaentrefurosy);

                boltArray3.Hole1 = true;
                boltArray3.SlottedHoleX = 14;
                boltArray3.SlottedHoleY = 0;


                if (!boltArray3.Insert())
                {
                    labelinformacao.Text = ("Erro ao inserir furos do Lado Direito do Elo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Direito do Elo!");
                }

                myModel.CommitChanges();
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar todos os parafusos do Lado Direito dos Elos: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar todos os parafusos do Lado Direito dos Elos!");
            }
        }

        private void GroupElementsC(PolyBeam polyBeam, Beam beam)
        {
            try
            {
                var assembly = beam.GetAssembly();
                assembly.Add(polyBeam);
                if (!assembly.Modify())
                {
                    labelinformacao.Text = ("Erro ao agrupar os elementos!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao agrupar os elementos!");
                }
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao agrupar elementos: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao agrupar os elementos!");

            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////// Madres em Z Costas //////////////////////////////////////////////////////////////////////////////////////

        private void ExecuteMacroZ()
        {
            string perfilmadre = comboBoxMadrePerfil.SelectedItem?.ToString();
            int LarguraChapa = 0;
            double afastamento = Convert.ToDouble(numericUpDownAfastamento.Value) / 2;
            Color corSelecionada = (Color)comboBoxCoresElos.SelectedItem;
            string MaterialElo = comboBoxMaterialElo.SelectedItem?.ToString();
            Color corSelecionadaMadre = (Color)comboBoxCorMadre.SelectedItem;

            string MaterialMadre = comboBoxMaterialMadre.SelectedItem?.ToString();
            int boltSize = 12;
            string Chapatipo = "";

            int TamExtraComp = 28;
            int TamExtraComp2 = 0;

            int TamExtraAltura1 = 0;
            int TamExtraAltura2 = 0;
            int TamExtraAltura3 = 0;
            string corSelecionadaReal = null;

            if (corSelecionada == Color.Black)
            {
                corSelecionadaReal = "0";
            }
            else if (corSelecionada == Color.Gray)
            {
                corSelecionadaReal = "1";
            }
            else if (corSelecionada == Color.Brown)
            {
                corSelecionadaReal = "2";
            }
            else if (corSelecionada == Color.Green)
            {
                corSelecionadaReal = "3";
            }
            else if (corSelecionada == Color.DarkBlue)
            {
                corSelecionadaReal = "4";
            }
            else if (corSelecionada == Color.FromArgb(64, 224, 208))
            {
                corSelecionadaReal = "5";
            }
            else if (corSelecionada == Color.Yellow)
            {
                corSelecionadaReal = "6";
            }
            else if (corSelecionada == Color.Purple)
            {
                corSelecionadaReal = "7";
            }
            else if (corSelecionada == Color.Brown)
            {
                corSelecionadaReal = "8";
            }

            string corSelecionadaRealMadre = null;

            if (corSelecionadaMadre == Color.Black)
            {
                corSelecionadaRealMadre = "0";
            }
            else if (corSelecionadaMadre == Color.Gray)
            {
                corSelecionadaRealMadre = "1";
            }
            else if (corSelecionadaMadre == Color.Brown)
            {
                corSelecionadaRealMadre = "2";
            }
            else if (corSelecionadaMadre == Color.Green)
            {
                corSelecionadaRealMadre = "3";
            }
            else if (corSelecionadaMadre == Color.DarkBlue)
            {
                corSelecionadaRealMadre = "4";
            }
            else if (corSelecionadaMadre == Color.FromArgb(64, 224, 208))
            {
                corSelecionadaRealMadre = "5";
            }
            else if (corSelecionadaMadre == Color.Yellow)
            {
                corSelecionadaRealMadre = "6";
            }
            else if (corSelecionadaMadre == Color.Purple)
            {
                corSelecionadaRealMadre = "7";
            }
            else if (corSelecionadaMadre == Color.Brown)
            {
                corSelecionadaRealMadre = "8";
            }

            if (perfilmadre.StartsWith("C140") || perfilmadre.StartsWith("Z140"))
            {
                Chapatipo = "Tipo 1";
                TamExtraAltura3 = 34;
                LarguraChapa = 6;
            }
            else if (perfilmadre.StartsWith("C170") || perfilmadre.StartsWith("Z170"))
            {
                Chapatipo = "Tipo 1";
                TamExtraAltura3 = 49;
                LarguraChapa = 6;
            }
            else if (perfilmadre.StartsWith("C200") || perfilmadre.StartsWith("Z200"))
            {
                Chapatipo = "Tipo 1";
                TamExtraAltura3 = 64;
                LarguraChapa = 6;
            }
            else if (perfilmadre.StartsWith("C240") || perfilmadre.StartsWith("Z240"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 60;
                LarguraChapa = 8;
            }
            else if (perfilmadre.StartsWith("C250") || perfilmadre.StartsWith("Z250"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 60;
                LarguraChapa = 8;
            }
            else if (perfilmadre.StartsWith("C270") || perfilmadre.StartsWith("Z270"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 75;
                LarguraChapa = 8;
            }
            else if (perfilmadre.StartsWith("C300") || perfilmadre.StartsWith("Z300"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 90;
                LarguraChapa = 8;
            }

            if (Chapatipo == "Tipo 1")
            {
                TamExtraComp2 = 55;
                TamExtraAltura1 = 29;
                TamExtraAltura2 = 72;
            }
            else if (Chapatipo == "Tipo 2")
            {
                TamExtraComp2 = 65;
                TamExtraAltura1 = 50;
                TamExtraAltura2 = 120;
            }

            int chapacomp = TamExtraComp + TamExtraComp2 + TamExtraComp;
            double deslocamentoZ = TamExtraAltura1 + TamExtraAltura2 + TamExtraAltura3;
            double deslocamentoY = 60;

            var myModel = new Model();

            label3.Text = TamExtraAltura1.ToString();
            label4.Text = TamExtraAltura2.ToString();
            label5.Text = TamExtraAltura3.ToString();
            label9.Text = deslocamentoZ.ToString();
            label12.Text = TamExtraComp2.ToString();
            label14.Text = LarguraChapa.ToString();
            label15.Text = Chapatipo;
            label16.Text = chapacomp.ToString();

            label9.Visible = true;
            CHA.Visible = true;
            esterisco.Visible = true;

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = "Falha ao conectar ao modelo Tekla Structures.";
                return;
            }

            try
            {
                var picker = new Picker();
                labelinformacao.Text = "Selecione as vigas para as Madres.";
                var selectedObjects = picker.PickObjects(Picker.PickObjectsEnum.PICK_N_OBJECTS, "Selecione as vigas para as Madres.");

                if (selectedObjects.GetSize() == 0)
                {
                    labelinformacao.Text = "Nenhuma viga foi selecionada!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Nenhuma viga foi selecionada!");
                    return;
                }

                var selectedBeams = new List<Beam>();

                while (selectedObjects.MoveNext())
                {
                    if (selectedObjects.Current is Beam beam)
                        selectedBeams.Add(beam);
                }

                labelinformacao.Text = "Selecione o ponto de referência (altura e lateral) na primeira viga.";
                Point pontoReferencia = picker.PickPoint("Selecione o ponto de referência (altura e lateral) na primeira viga.");

                var points = selectedBeams.Select(beam =>
                {
                    var centro = GetCenterPointZ(beam);
                    return new Point(centro.X, pontoReferencia.Y, pontoReferencia.Z);
                }).ToList();

                if (points.Count < 2)
                {
                    labelinformacao.Text = "Pontos insuficientes!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Pontos insuficientes!");
                    return;
                }

                var elementosCriados = new List<(Point BasePoint, PolyBeam Chapa, Beam VigaCriada, Beam VigaSelecionada)>();

                for (int i = 0; i < points.Count - 1; i++)
                {
                    var currentPoint = points[i];
                    var nextPoint = points[i + 1];

                    double dxStart = 0;
                    double dxEnd = 0;
                    int total = points.Count;

                    if (total == 2)
                    {
                        dxStart = -Convert.ToDouble(numericUpDownafastamentoEsq.Value);
                        dxEnd = Convert.ToDouble(numericUpDownafastamentoDto.Value);
                    }
                    else if (i == 0)
                    {
                        dxStart = -Convert.ToDouble(numericUpDownafastamentoEsq.Value);
                        dxEnd = -afastamento;
                    }
                    else if (i == total - 2)
                    {
                        dxStart = afastamento;
                        dxEnd = Convert.ToDouble(numericUpDownafastamentoDto.Value);
                    }
                    else
                    {
                        dxStart = afastamento;
                        dxEnd = -afastamento;
                    }

                    var vigaCriada = CreateProfileBetweenPointsZ(currentPoint, nextPoint, perfilmadre, MaterialMadre, corSelecionadaRealMadre, dxStart, dxEnd);
                    var chapa = CreatePolyBeamPlateZ(currentPoint, deslocamentoZ, deslocamentoY, chapacomp, LarguraChapa, corSelecionadaReal, MaterialElo);
                    var vigaSelecionadaObj = selectedBeams[i];

                    if (vigaCriada != null && chapa != null && vigaSelecionadaObj != null)
                    {
                        CreateBoltPlateVigaZ(chapa, vigaSelecionadaObj, deslocamentoZ, deslocamentoY, deslocamentoY / 2, deslocamentoY / 2, 50, boltSize);
                        GroupElementsZ(chapa, vigaSelecionadaObj);
                        elementosCriados.Add((currentPoint, chapa, vigaCriada, vigaSelecionadaObj));
                    }
                }

                var ultimaMadreReal = elementosCriados.Last().VigaCriada;
                var ultimaVigaSelecionada = selectedBeams.LastOrDefault();
                var chapaUltima = CreatePolyBeamPlateZ(points.Last(), deslocamentoZ, deslocamentoY, chapacomp, LarguraChapa, corSelecionadaReal, MaterialElo);

                if (chapaUltima != null && ultimaVigaSelecionada != null)
                {
                    CreateBoltPlateVigaZ(
                        chapaUltima,
                        ultimaVigaSelecionada,
                        deslocamentoZ,
                        deslocamentoY,
                        deslocamentoY / 2,
                        deslocamentoY / 2,
                        50,
                        boltSize
                    );
                    GroupElementsZ(chapaUltima, ultimaVigaSelecionada);
                    elementosCriados.Add((points.Last(), chapaUltima, ultimaMadreReal, ultimaVigaSelecionada));
                }

                var primeiraMadre = elementosCriados.First().VigaCriada;

                for (int i = 0; i < elementosCriados.Count; i++)
                {
                    var elemento = elementosCriados[i];

                    double dxstartbolt = TamExtraAltura1;
                    double dxendbolt = TamExtraAltura1;
                    double distanciaentrefurosx = TamExtraAltura2;
                    double dzstartbolt = 0;
                    double dzendbolt = 0;
                    int distanciaentrefurosy = 0;

                    bool isFirst = (i == 0);
                    bool isLast = (i == elementosCriados.Count - 1);

                    if (isFirst)
                    {
                        distanciaentrefurosy = TamExtraComp2;
                        CreateBoltsPlateVigaLeftZ(elemento.Chapa, primeiraMadre, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsZ(elemento.Chapa, primeiraMadre);
                    }
                    else if (isLast)
                    {
                        distanciaentrefurosy = TamExtraComp2;
                        CreateBoltsPlateVigaRightZ(elemento.Chapa, ultimaMadreReal, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsZ(elemento.Chapa, ultimaMadreReal);
                    }
                    else
                    {
                        distanciaentrefurosy = 0;
                        dzstartbolt = (double)TamExtraComp2 / 2; ;
                        dzendbolt = (double)TamExtraComp2 / 2; ;

                        var madreEsquerda = elementosCriados[i - 1].VigaCriada;
                        var madreDireita = elementosCriados[i].VigaCriada;

                        CreateBoltsPlateVigaLeftZ(elemento.Chapa, madreEsquerda, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsZ(elemento.Chapa, madreEsquerda);

                        CreateBoltsPlateVigaRightZ(elemento.Chapa, madreDireita, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsZ(elemento.Chapa, madreDireita);
                    }
                }

                myModel.CommitChanges();
                labelinformacao.Text = "Componentes inseridos com sucesso!";
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Componentes inseridos com sucesso!");
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ("Erro: " + ex.Message + " Por Favor , Tente Novamente!");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro por Favor , Tente Novamente!");
            }
        }

        private Point GetCenterPointZ(Beam beam)
        {
            var start = beam.StartPoint;
            var end = beam.EndPoint;

            return new Point(
                (start.X + end.X) / 2.0,
                (start.Y + end.Y) / 2.0,
                (start.Z + end.Z) / 2.0
            );
        }

        private Beam CreateProfileBetweenPointsZ(Point startPoint, Point endPoint, string profileString, string MaterialMadre, string corSelecionadaRealMadre, double dxStart, double dxEnd)
        {
            try
            {
                var beam = new Beam
                {
                    StartPoint = startPoint,
                    EndPoint = endPoint,
                    Profile = { ProfileString = profileString },
                    Material = { MaterialString = MaterialMadre },
                    Class = corSelecionadaRealMadre,
                    Name = "Madre C",
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.FRONT
                    },
                    StartPointOffset = new Offset { Dx = dxStart },
                    EndPointOffset = new Offset { Dx = dxEnd }
                };

                if (beam.Insert())
                    return beam;

                labelinformacao.Text = "Falha ao inserir as Madres criada.";
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar as Madres!");
                return null;
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar as Madres!  {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar as Madres!");
                return null;
            }
        }

        private PolyBeam CreatePolyBeamPlateZ(Point startPoint, double deslocamentoZ, double deslocamentoY, int chapacomp, int LarguraChapa, string corSelecionadaReal, string MaterialElo)
        {

            try
            {
                var polyBeam = new PolyBeam
                {
                    Profile = new Profile { ProfileString = $"CHA{LarguraChapa}*{chapacomp}" },
                    Material = new Material { MaterialString = MaterialElo },
                    Class = corSelecionadaReal,
                    Name = "Elo",
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.RIGHT,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    }
                };

                polyBeam.Contour.ContourPoints.Add(new ContourPoint(new Point(startPoint.X, startPoint.Y, startPoint.Z + deslocamentoZ), null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(startPoint, null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(new Point(startPoint.X, startPoint.Y - deslocamentoY, startPoint.Z), null));

                if (polyBeam.Insert())
                    return polyBeam;

                labelinformacao.Text = "Erro ao inserir os Elos!";
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir os Elos!");
                return null;
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao inserir os Elos! {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir os Elos!");
                return null;
            }
        }        

        private void CreateBoltPlateVigaZ(PolyBeam polyBeam, Beam beam, double deslocamentoZ, double deslocamentoY, double dxstartbolt, double dxendbolt, double distanciaentrefuros, double boltSize)
        {
            var myModel = new Model();

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = ("Falha ao conectar ao modelo Tekla Structures.");
                return;
            }

            try
            {
                if (polyBeam.Contour.ContourPoints.Count < 2)
                {
                    labelinformacao.Text = ("Os Elos não possui pontos suficientes para criar parafusos entre a viga e elo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Os Elos não possui pontos suficientes para criar parafusos entre a viga e elo!");
                    return;
                }

                var startPoint = (ContourPoint)polyBeam.Contour.ContourPoints[0];
                var endPoint = (ContourPoint)polyBeam.Contour.ContourPoints[polyBeam.Contour.ContourPoints.Count - 1];

                var boltArray = new BoltArray
                {
                    PartToBoltTo = beam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = true,
                    Washer1 = true,
                    Washer2 = true,
                    Nut1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.FRONT,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z - deslocamentoZ);
                boltArray.SecondPosition = new Point(endPoint.X, endPoint.Y, endPoint.Z);

                boltArray.StartPointOffset.Dx = dxstartbolt;
                boltArray.EndPointOffset.Dx = dxendbolt;

                boltArray.AddBoltDistX(0);
                boltArray.AddBoltDistY(distanciaentrefuros);

                boltArray.Hole1 = true;
                boltArray.SlottedHoleX = 14;
                boltArray.SlottedHoleY = 0;

                if (!boltArray.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir parafusos entre a viga e elo!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir parafusos entre a viga e elo!");
                }

                myModel.CommitChanges();
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar parafusos entre a viga e elo: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar parafusos entre a viga e elo!");
            }
        }

        private void CreateBoltsPlateVigaLeftZ(PolyBeam polyBeam, Beam beam, double deslocamentoZ, double deslocamentoY, double dxstartbolt, double dxendbolt, double dzstartbolt, double dzendbolt, double distanciaentrefurosx, int distanciaentrefurosy, double boltSize)
        {
            var myModel = new Model();

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = "Falha ao conectar ao modelo Tekla Structures.";
                return;
            }

            try
            {
                if (polyBeam.Contour.ContourPoints.Count < 2)
                {
                    labelinformacao.Text = ("Os Elos não possui pontos suficientes para criar parafusos do Lado Esquerdo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Os Elos não possui pontos suficientes para criar parafusos do Lado Esquerdo!");
                    return;
                }

                var startPoint = (ContourPoint)polyBeam.Contour.ContourPoints[0];
                var endPoint = (ContourPoint)polyBeam.Contour.ContourPoints[polyBeam.Contour.ContourPoints.Count - 1];

                var boltArray = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = true,
                    Washer1 = true,
                    Nut1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray.SecondPosition = new Point(endPoint.X, endPoint.Y + deslocamentoY, endPoint.Z);

                boltArray.StartPointOffset.Dx = dxstartbolt;
                boltArray.EndPointOffset.Dx = dxendbolt;

                boltArray.StartPointOffset.Dz = dzstartbolt;
                boltArray.EndPointOffset.Dz = dzendbolt;

                boltArray.AddBoltDistX(distanciaentrefurosx);
                boltArray.AddBoltDistY(distanciaentrefurosy);

                boltArray.Hole1 = true;
                boltArray.Hole2 = true;
                boltArray.Hole3 = true;
                boltArray.Hole4 = true;
                boltArray.Hole5 = true;
                boltArray.HoleType = BoltHoleTypeEnum.HOLE_TYPE_NO_HOLE;

                if (!boltArray.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir parafusos do Lado Esquerdo da (Madre / Elo).";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir parafusos do Lado Esquerdo da (Madre / Elo).");
                }

                var boltArray2 = new BoltArray
                {
                    PartToBoltTo = beam,
                    PartToBeBolted = beam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray2.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray2.SecondPosition = new Point(endPoint.X, endPoint.Y + deslocamentoY, endPoint.Z);

                boltArray2.StartPointOffset.Dx = dxstartbolt;
                boltArray2.EndPointOffset.Dx = dxendbolt;

                boltArray2.StartPointOffset.Dz = dzstartbolt;
                boltArray2.EndPointOffset.Dz = dzendbolt;


                boltArray2.AddBoltDistX(distanciaentrefurosx);
                boltArray2.AddBoltDistY(distanciaentrefurosy);

                boltArray2.Hole1 = true;
                boltArray2.SlottedHoleX = 0;
                boltArray2.SlottedHoleY = 14;


                if (!boltArray2.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir furos do Lado Esquerdo da Madre!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Esquerdo da Madre!");
                }

                var boltArray3 = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray3.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray3.SecondPosition = new Point(endPoint.X, endPoint.Y + deslocamentoY, endPoint.Z);

                boltArray3.StartPointOffset.Dx = dxstartbolt;
                boltArray3.EndPointOffset.Dx = dxendbolt;

                boltArray3.StartPointOffset.Dz = dzstartbolt;
                boltArray3.EndPointOffset.Dz = dzendbolt;


                boltArray3.AddBoltDistX(distanciaentrefurosx);
                boltArray3.AddBoltDistY(distanciaentrefurosy);

                boltArray3.Hole1 = true;
                boltArray3.SlottedHoleX = 14;
                boltArray3.SlottedHoleY = 0;


                if (!boltArray3.Insert())
                {
                    labelinformacao.Text = ("Erro ao inserir furos do Lado Esquerdo do Elo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Esquerdo do Elo!");
                }

                myModel.CommitChanges();
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar todos os parafusos do Lado Esquerdo dos Elos: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar todos os parafusos do Lado Esquerdo dos Elos!");
            }
        }

        private void CreateBoltsPlateVigaRightZ(PolyBeam polyBeam, Beam beam, double deslocamentoZ, double deslocamentoY, double dxstartbolt, double dxendbolt, double dzstartbolt, double dzendbolt, double distanciaentrefurosx, int distanciaentrefurosy, double boltSize)
        {
            var myModel = new Model();

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = ("Falha ao conectar ao modelo Tekla Structures.");
                return;
            }

            try
            {
                if (polyBeam.Contour.ContourPoints.Count < 2)
                {
                    labelinformacao.Text = ("Os Elos não possui pontos suficientes para criar parafusos do Lado Direito!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Os Elos não possui pontos suficientes para criar parafusos do Lado Direito!");
                    return;
                }

                var startPoint = (ContourPoint)polyBeam.Contour.ContourPoints[0];
                var endPoint = (ContourPoint)polyBeam.Contour.ContourPoints[polyBeam.Contour.ContourPoints.Count - 1];

                var boltArray = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = true,
                    Washer1 = true,
                    Nut1 = true,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray.SecondPosition = new Point(endPoint.X, endPoint.Y + deslocamentoY, endPoint.Z);

                boltArray.StartPointOffset.Dx = dxstartbolt;
                boltArray.EndPointOffset.Dx = dxendbolt;

                boltArray.StartPointOffset.Dz = -dzstartbolt;
                boltArray.EndPointOffset.Dz = -dzendbolt;

                boltArray.AddBoltDistX(distanciaentrefurosx);
                boltArray.AddBoltDistY(distanciaentrefurosy);

                boltArray.Hole1 = true;
                boltArray.Hole2 = true;
                boltArray.Hole3 = true;
                boltArray.Hole4 = true;
                boltArray.Hole5 = true;
                boltArray.HoleType = BoltHoleTypeEnum.HOLE_TYPE_NO_HOLE;

                if (!boltArray.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir parafusos do Lado Direito (Madre / Elo).";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir parafusos do Lado Direito (Madre / Elo).");
                }

                var boltArray2 = new BoltArray
                {
                    PartToBoltTo = beam,
                    PartToBeBolted = beam,
                    BoltSize = boltSize,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Tolerance = 2.0,
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray2.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray2.SecondPosition = new Point(endPoint.X, endPoint.Y + deslocamentoY, endPoint.Z);

                boltArray2.StartPointOffset.Dx = dxstartbolt;
                boltArray2.EndPointOffset.Dx = dxendbolt;

                boltArray2.StartPointOffset.Dz = -dzstartbolt;
                boltArray2.EndPointOffset.Dz = -dzendbolt;

                boltArray2.AddBoltDistX(distanciaentrefurosx);
                boltArray2.AddBoltDistY(distanciaentrefurosy);

                boltArray2.SlottedHoleX = 0;
                boltArray2.SlottedHoleY = 14;

                if (!boltArray2.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir furos do Lado Direito da Madre!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Direito da Madre!");
                }
                var boltArray3 = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray3.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray3.SecondPosition = new Point(endPoint.X, endPoint.Y + deslocamentoY, endPoint.Z);

                boltArray3.StartPointOffset.Dx = dxstartbolt;
                boltArray3.EndPointOffset.Dx = dxendbolt;

                boltArray3.StartPointOffset.Dz = -dzstartbolt;
                boltArray3.EndPointOffset.Dz = -dzendbolt;


                boltArray3.AddBoltDistX(distanciaentrefurosx);
                boltArray3.AddBoltDistY(distanciaentrefurosy);

                boltArray3.Hole1 = true;
                boltArray3.SlottedHoleX = 14;
                boltArray3.SlottedHoleY = 0;


                if (!boltArray3.Insert())
                {
                    labelinformacao.Text = ("Erro ao inserir furos do Lado Direito do Elo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Direito do Elo!");
                }

                myModel.CommitChanges();
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar todos os parafusos do Lado Direito dos Elos: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar todos os parafusos do Lado Direito dos Elos!");
            }
        }

        private void GroupElementsZ(PolyBeam polyBeam, Beam beam)
        {
            try
            {
                var assembly = beam.GetAssembly();
                assembly.Add(polyBeam);
                if (!assembly.Modify())
                {
                    labelinformacao.Text = ("Erro ao agrupar os elementos!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao agrupar os elementos!");
                }
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao agrupar elementos: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao agrupar os elementos!");
            }
        }

        /////////////////////////////////////////////////////////////////////////////////////////////// Inverso //////////////////////////////////////////////////////////////////////////////////////

        ////////////////////////////////////////////////////////////////////////////////////////// Madres em C Frente //////////////////////////////////////////////////////////////////////////////////////
         
        private void ExecuteMacroC2()
        {
            string perfilmadre = comboBoxMadrePerfil.SelectedItem?.ToString();
            int LarguraChapa = 0;
            double afastamento = Convert.ToDouble(numericUpDownAfastamento.Value) / 2;
            Color corSelecionada = (Color)comboBoxCoresElos.SelectedItem;
            string MaterialElo = comboBoxMaterialElo.SelectedItem?.ToString();
            Color corSelecionadaMadre = (Color)comboBoxCorMadre.SelectedItem;

            string MaterialMadre = comboBoxMaterialMadre.SelectedItem?.ToString();
            int boltSize = 12;
            string Chapatipo = "";

            int TamExtraComp = 28;
            int TamExtraComp2 = 0;

            int TamExtraAltura1 = 0;
            int TamExtraAltura2 = 0;
            int TamExtraAltura3 = 0;
            string corSelecionadaReal = null;

            if (corSelecionada == Color.Black)
            {
                corSelecionadaReal = "0";
            }
            else if (corSelecionada == Color.Gray)
            {
                corSelecionadaReal = "1";
            }
            else if (corSelecionada == Color.Brown)
            {
                corSelecionadaReal = "2";
            }
            else if (corSelecionada == Color.Green)
            {
                corSelecionadaReal = "3";
            }
            else if (corSelecionada == Color.DarkBlue)
            {
                corSelecionadaReal = "4";
            }
            else if (corSelecionada == Color.FromArgb(64, 224, 208))
            {
                corSelecionadaReal = "5";
            }
            else if (corSelecionada == Color.Yellow)
            {
                corSelecionadaReal = "6";
            }
            else if (corSelecionada == Color.Purple)
            {
                corSelecionadaReal = "7";
            }
            else if (corSelecionada == Color.Brown)
            {
                corSelecionadaReal = "8";
            }

            string corSelecionadaRealMadre = null;

            if (corSelecionadaMadre == Color.Black)
            {
                corSelecionadaRealMadre = "0";
            }
            else if (corSelecionadaMadre == Color.Gray)
            {
                corSelecionadaRealMadre = "1";
            }
            else if (corSelecionadaMadre == Color.Brown)
            {
                corSelecionadaRealMadre = "2";
            }
            else if (corSelecionadaMadre == Color.Green)
            {
                corSelecionadaRealMadre = "3";
            }
            else if (corSelecionadaMadre == Color.DarkBlue)
            {
                corSelecionadaRealMadre = "4";
            }
            else if (corSelecionadaMadre == Color.FromArgb(64, 224, 208))
            {
                corSelecionadaRealMadre = "5";
            }
            else if (corSelecionadaMadre == Color.Yellow)
            {
                corSelecionadaRealMadre = "6";
            }
            else if (corSelecionadaMadre == Color.Purple)
            {
                corSelecionadaRealMadre = "7";
            }
            else if (corSelecionadaMadre == Color.Brown)
            {
                corSelecionadaRealMadre = "8";
            }

            if (perfilmadre.StartsWith("C140") || perfilmadre.StartsWith("Z140"))
            {
                Chapatipo = "Tipo 1";
                TamExtraAltura3 = 34;
                LarguraChapa = 6;
            }
            else if (perfilmadre.StartsWith("C170") || perfilmadre.StartsWith("Z170"))
            {
                Chapatipo = "Tipo 1";
                TamExtraAltura3 = 49;
                LarguraChapa = 6;
            }
            else if (perfilmadre.StartsWith("C200") || perfilmadre.StartsWith("Z200"))
            {
                Chapatipo = "Tipo 1";
                TamExtraAltura3 = 64;
                LarguraChapa = 6;
            }
            else if (perfilmadre.StartsWith("C240") || perfilmadre.StartsWith("Z240"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 60;
                LarguraChapa = 8;
            }
            else if (perfilmadre.StartsWith("C250") || perfilmadre.StartsWith("Z250"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 60;
                LarguraChapa = 8;
            }
            else if (perfilmadre.StartsWith("C270") || perfilmadre.StartsWith("Z270"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 75;
                LarguraChapa = 8;
            }
            else if (perfilmadre.StartsWith("C300") || perfilmadre.StartsWith("Z300"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 90;
                LarguraChapa = 8;
            }

            if (Chapatipo == "Tipo 1")
            {
                TamExtraComp2 = 55;
                TamExtraAltura1 = 29;
                TamExtraAltura2 = 72;
            }
            else if (Chapatipo == "Tipo 2")
            {
                TamExtraComp2 = 65;
                TamExtraAltura1 = 50;
                TamExtraAltura2 = 120;
            }

            int chapacomp = TamExtraComp + TamExtraComp2 + TamExtraComp;
            double deslocamentoZ = TamExtraAltura1 + TamExtraAltura2 + TamExtraAltura3;
            double deslocamentoY = 60;

            var myModel = new Model();

            label3.Text = TamExtraAltura1.ToString();
            label4.Text = TamExtraAltura2.ToString();
            label5.Text = TamExtraAltura3.ToString();
            label9.Text = deslocamentoZ.ToString();
            label12.Text = TamExtraComp2.ToString();
            label14.Text = LarguraChapa.ToString();
            label15.Text = Chapatipo;
            label16.Text = chapacomp.ToString();

            label9.Visible = true;
            CHA.Visible = true;
            esterisco.Visible = true;



            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = "Falha ao conectar ao modelo Tekla Structures.";
                return;
            }

            try
            {
                var picker = new Picker();
                labelinformacao.Text = "Selecione as vigas para as Madres.";
                var selectedObjects = picker.PickObjects(Picker.PickObjectsEnum.PICK_N_OBJECTS, "Selecione as vigas para as Madres.");

                if (selectedObjects.GetSize() == 0)
                {
                    labelinformacao.Text = "Nenhuma viga foi selecionada!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Nenhuma viga foi selecionada!");
                    return;
                }

                var selectedBeams = new List<Beam>();

                while (selectedObjects.MoveNext())
                {
                    if (selectedObjects.Current is Beam beam)
                        selectedBeams.Add(beam);
                }

                labelinformacao.Text = "Selecione o ponto de referência na primeira Viga selecionada.";
                Point pontoReferencia = picker.PickPoint("Selecione o ponto de referência (altura e lateral) na primeira viga");

                var points = selectedBeams.Select(beam =>
                {
                    var centro = GetCenterPointC2(beam);
                    return new Point(centro.X, pontoReferencia.Y, pontoReferencia.Z);
                }).ToList();

                if (points.Count < 2)
                {
                    labelinformacao.Text = "Pontos insuficientes!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Pontos insuficientes!");
                    return;
                }

                var elementosCriados = new List<(Point BasePoint, PolyBeam Chapa, Beam VigaCriada, Beam VigaSelecionada)>();

                for (int i = 0; i < points.Count - 1; i++)
                {
                    var currentPoint = points[i];
                    var nextPoint = points[i + 1];

                    double dxStart = 0;
                    double dxEnd = 0;
                    int total = points.Count;

                    if (total == 2)
                    {
                        dxStart = -Convert.ToDouble(numericUpDownafastamentoEsq.Value);
                        dxEnd = Convert.ToDouble(numericUpDownafastamentoDto.Value);
                    }
                    else if (i == 0)
                    {
                        dxStart = -Convert.ToDouble(numericUpDownafastamentoEsq.Value);
                        dxEnd = -afastamento;
                    }
                    else if (i == total - 2)
                    {
                        dxStart = afastamento;
                        dxEnd = Convert.ToDouble(numericUpDownafastamentoDto.Value);
                    }
                    else
                    {
                        dxStart = afastamento;
                        dxEnd = -afastamento;
                    }

                    var vigaCriada = CreateProfileBetweenPointsC2(currentPoint, nextPoint, perfilmadre, MaterialMadre, corSelecionadaRealMadre, dxStart, dxEnd);
                    var chapa = CreatePolyBeamPlateC2(currentPoint, deslocamentoZ, deslocamentoY, chapacomp, LarguraChapa, corSelecionadaReal, MaterialElo);
                    var vigaSelecionadaObj = selectedBeams[i];

                    if (vigaCriada != null && chapa != null && vigaSelecionadaObj != null)
                    {
                        CreateBoltPlateVigaC2(chapa, vigaSelecionadaObj, deslocamentoZ, deslocamentoY, deslocamentoY / 2, deslocamentoY / 2, 50, boltSize);
                        GroupElementsC2(chapa, vigaSelecionadaObj);
                        elementosCriados.Add((currentPoint, chapa, vigaCriada, vigaSelecionadaObj));
                    }
                }

                var ultimaMadreReal = elementosCriados.Last().VigaCriada;
                var ultimaVigaSelecionada = selectedBeams.LastOrDefault();
                var chapaUltima = CreatePolyBeamPlateC2(points.Last(), deslocamentoZ, deslocamentoY, chapacomp, LarguraChapa, corSelecionadaReal, MaterialElo);

                if (chapaUltima != null && ultimaVigaSelecionada != null)
                {
                    CreateBoltPlateVigaC2(
                        chapaUltima,
                        ultimaVigaSelecionada,
                        deslocamentoZ,
                        deslocamentoY,
                        deslocamentoY / 2,
                        deslocamentoY / 2,
                        50,
                        boltSize
                    );
                    GroupElementsC2(chapaUltima, ultimaVigaSelecionada);
                    elementosCriados.Add((points.Last(), chapaUltima, ultimaMadreReal, ultimaVigaSelecionada));
                }

                var primeiraMadre = elementosCriados.First().VigaCriada;

                for (int i = 0; i < elementosCriados.Count; i++)
                {
                    var elemento = elementosCriados[i];

                    double dxstartbolt = TamExtraAltura1;
                    double dxendbolt = TamExtraAltura1;
                    double distanciaentrefurosx = TamExtraAltura2;
                    double dzstartbolt = 0;
                    double dzendbolt = 0;
                    int distanciaentrefurosy = 0;

                    bool isFirst = (i == 0);
                    bool isLast = (i == elementosCriados.Count - 1);

                    if (isFirst)
                    {
                        distanciaentrefurosy = TamExtraComp2;
                        CreateBoltsPlateVigaLeftC2(elemento.Chapa, primeiraMadre, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsC2(elemento.Chapa, primeiraMadre);
                    }
                    else if (isLast)
                    {
                        distanciaentrefurosy = TamExtraComp2;
                        CreateBoltsPlateVigaRightC2(elemento.Chapa, ultimaMadreReal, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsC2(elemento.Chapa, ultimaMadreReal);
                    }
                    else
                    {
                        distanciaentrefurosy = 0;
                        dzstartbolt = (double)TamExtraComp2 / 2; ;
                        dzendbolt = (double)TamExtraComp2 / 2; ;

                        var madreEsquerda = elementosCriados[i].VigaCriada;
                        var madreDireita = elementosCriados[i - 1].VigaCriada;

                        CreateBoltsPlateVigaLeftC2(elemento.Chapa, madreEsquerda, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsC2(elemento.Chapa, madreEsquerda);

                        CreateBoltsPlateVigaRightC2(elemento.Chapa, madreDireita, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsC2(elemento.Chapa, madreDireita);
                    }
                }

                myModel.CommitChanges();
                labelinformacao.Text = "Componentes inseridos com sucesso!";
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Componentes inseridos com sucesso!");

            }
            catch (Exception ex)
            {
                labelinformacao.Text = ("Erro: " + ex.Message + " Por Favor , Tente Novamente!");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro por Favor , Tente Novamente!");
            }
        }

        private Point GetCenterPointC2(Beam beam)
        {
            var start = beam.StartPoint;
            var end = beam.EndPoint;

            return new Point(
                (start.X + end.X) / 2.0,
                (start.Y + end.Y) / 2.0,
                (start.Z + end.Z) / 2.0
            );
        }

        private Beam CreateProfileBetweenPointsC2(Point startPoint, Point endPoint, string profileString, string MaterialMadre, string corSelecionadaRealMadre, double dxStart, double dxEnd)
        {
            try
            {
                var beam = new Beam
                {
                    StartPoint = startPoint,
                    EndPoint = endPoint,
                    Profile = { ProfileString = profileString },
                    Material = { MaterialString = MaterialMadre },
                    Class = corSelecionadaRealMadre,
                    Name = "Madre C",
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.LEFT,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.FRONT
                    },
                    StartPointOffset = new Offset { Dx = dxStart },
                    EndPointOffset = new Offset { Dx = dxEnd }
                };

                if (beam.Insert())
                    return beam;

                labelinformacao.Text = "Falha ao inserir as Madres criada.";
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar as Madres!");
                return null;
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar as Madres!  {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar as Madres!");
                return null;
            }
        }

        private PolyBeam CreatePolyBeamPlateC2(Point startPoint, double deslocamentoZ, double deslocamentoY, int chapacomp, int LarguraChapa, string corSelecionadaReal, string MaterialElo)
        {

            try
            {
                var polyBeam = new PolyBeam
                {
                    Profile = new Profile { ProfileString = $"CHA{LarguraChapa}*{chapacomp}" },
                    Material = new Material { MaterialString = MaterialElo },
                    Class = corSelecionadaReal,
                    Name = "Elo",
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.RIGHT,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    }
                };

                polyBeam.Contour.ContourPoints.Add(new ContourPoint(new Point(startPoint.X, startPoint.Y, startPoint.Z + deslocamentoZ), null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(startPoint, null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(new Point(startPoint.X, startPoint.Y - deslocamentoY, startPoint.Z), null));

                if (polyBeam.Insert())
                    return polyBeam;

                labelinformacao.Text = "Erro ao inserir os Elos!";
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir os Elos!");
                return null;
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao inserir os Elos! {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir os Elos!");
                return null;
            }
        }

        private void CreateBoltPlateVigaC2(PolyBeam polyBeam, Beam beam, double deslocamentoZ, double deslocamentoY, double dxstartbolt, double dxendbolt, double distanciaentrefuros, double boltSize)
        {
            var myModel = new Model();

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = ("Falha ao conectar ao modelo Tekla Structures.");
                return;
            }

            try
            {
                if (polyBeam.Contour.ContourPoints.Count < 2)
                {
                    labelinformacao.Text = ("Os Elos não possui pontos suficientes para criar parafusos entre a viga e elo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Os Elos não possui pontos suficientes para criar parafusos entre a viga e elo!");
                    return;
                }

                var startPoint = (ContourPoint)polyBeam.Contour.ContourPoints[0];
                var endPoint = (ContourPoint)polyBeam.Contour.ContourPoints[polyBeam.Contour.ContourPoints.Count - 1];

                var boltArray = new BoltArray
                {
                    PartToBoltTo = beam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = true,
                    Washer1 = true,
                    Washer2 = true,
                    Nut1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.FRONT,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z - deslocamentoZ);
                boltArray.SecondPosition = new Point(endPoint.X, endPoint.Y, endPoint.Z);

                boltArray.StartPointOffset.Dx = dxstartbolt;
                boltArray.EndPointOffset.Dx = dxendbolt;

                boltArray.AddBoltDistX(0);
                boltArray.AddBoltDistY(distanciaentrefuros);

                boltArray.Hole1 = true;
                boltArray.SlottedHoleX = 14;
                boltArray.SlottedHoleY = 0;

                if (!boltArray.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir parafusos entre a viga e elo!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir parafusos entre a viga e elo!");
                }

                myModel.CommitChanges();
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar parafusos entre a viga e elo: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar parafusos entre a viga e elo!");
            }
        }

        private void CreateBoltsPlateVigaLeftC2(PolyBeam polyBeam, Beam beam, double deslocamentoZ, double deslocamentoY, double dxstartbolt, double dxendbolt, double dzstartbolt, double dzendbolt, double distanciaentrefurosx, int distanciaentrefurosy, double boltSize)
        {
            var myModel = new Model();

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = "Falha ao conectar ao modelo Tekla Structures.";
                return;
            }

            try
            {
                if (polyBeam.Contour.ContourPoints.Count < 2)
                {
                    labelinformacao.Text = ("Os Elos não possui pontos suficientes para criar parafusos do Lado Esquerdo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Os Elos não possui pontos suficientes para criar parafusos do Lado Esquerdo!");
                    return;
                }

                var startPoint = (ContourPoint)polyBeam.Contour.ContourPoints[0];
                var endPoint = (ContourPoint)polyBeam.Contour.ContourPoints[polyBeam.Contour.ContourPoints.Count - 1];

                var boltArray = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = true,
                    Washer1 = true,
                    Nut1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray.SecondPosition = new Point(endPoint.X, endPoint.Y + deslocamentoY, endPoint.Z);

                boltArray.StartPointOffset.Dx = dxstartbolt;
                boltArray.EndPointOffset.Dx = dxendbolt;

                boltArray.StartPointOffset.Dz = dzstartbolt;
                boltArray.EndPointOffset.Dz = dzendbolt;

                boltArray.AddBoltDistX(distanciaentrefurosx);
                boltArray.AddBoltDistY(distanciaentrefurosy);

                boltArray.Hole1 = true;
                boltArray.Hole2 = true;
                boltArray.Hole3 = true;
                boltArray.Hole4 = true;
                boltArray.Hole5 = true;
                boltArray.HoleType = BoltHoleTypeEnum.HOLE_TYPE_NO_HOLE;

                if (!boltArray.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir parafusos  do Lado Esquerdo da (Madre / Elo).";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir parafusos do Lado Esquerdo da (Madre / Elo).");
                }

                var boltArray2 = new BoltArray
                {
                    PartToBoltTo = beam,
                    PartToBeBolted = beam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray2.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray2.SecondPosition = new Point(endPoint.X, endPoint.Y + deslocamentoY, endPoint.Z);

                boltArray2.StartPointOffset.Dx = dxstartbolt;
                boltArray2.EndPointOffset.Dx = dxendbolt;

                boltArray2.StartPointOffset.Dz = dzstartbolt;
                boltArray2.EndPointOffset.Dz = dzendbolt;


                boltArray2.AddBoltDistX(distanciaentrefurosx);
                boltArray2.AddBoltDistY(distanciaentrefurosy);

                boltArray2.Hole1 = true;
                boltArray2.SlottedHoleX = 0;
                boltArray2.SlottedHoleY = 14;


                if (!boltArray2.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir furos do Lado Esquerdo da Madre!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Esquerdo da Madre!");
                }

                var boltArray3 = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray3.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray3.SecondPosition = new Point(endPoint.X, endPoint.Y + deslocamentoY, endPoint.Z);

                boltArray3.StartPointOffset.Dx = dxstartbolt;
                boltArray3.EndPointOffset.Dx = dxendbolt;

                boltArray3.StartPointOffset.Dz = dzstartbolt;
                boltArray3.EndPointOffset.Dz = dzendbolt;


                boltArray3.AddBoltDistX(distanciaentrefurosx);
                boltArray3.AddBoltDistY(distanciaentrefurosy);

                boltArray3.Hole1 = true;
                boltArray3.SlottedHoleX = 14;
                boltArray3.SlottedHoleY = 0;


                if (!boltArray3.Insert())
                {
                    labelinformacao.Text = ("Erro ao inserir furos do Lado Esquerdo do Elo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Esquerdo do Elo!");
                }

                myModel.CommitChanges();
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar todos os parafusos do Lado Esquerdo dos Elos: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar todos os parafusos do Lado Esquerdo dos Elos!");
            }
        }

        private void CreateBoltsPlateVigaRightC2(PolyBeam polyBeam, Beam beam, double deslocamentoZ, double deslocamentoY, double dxstartbolt, double dxendbolt, double dzstartbolt, double dzendbolt, double distanciaentrefurosx, int distanciaentrefurosy, double boltSize)
        {
            var myModel = new Model();

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = ("Falha ao conectar ao modelo Tekla Structures.");
                return;
            }

            try
            {
                if (polyBeam.Contour.ContourPoints.Count < 2)
                {
                    labelinformacao.Text = ("Os Elos não possui pontos suficientes para criar parafusos do Lado Direito!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Os Elos não possui pontos suficientes para criar parafusos do Lado Direito!");
                    return;
                }

                var startPoint = (ContourPoint)polyBeam.Contour.ContourPoints[0];
                var endPoint = (ContourPoint)polyBeam.Contour.ContourPoints[polyBeam.Contour.ContourPoints.Count - 1];

                var boltArray = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = true,
                    Washer1 = true,
                    Nut1 = true,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray.SecondPosition = new Point(endPoint.X, endPoint.Y + deslocamentoY, endPoint.Z);

                boltArray.StartPointOffset.Dx = dxstartbolt;
                boltArray.EndPointOffset.Dx = dxendbolt;

                boltArray.StartPointOffset.Dz = -dzstartbolt;
                boltArray.EndPointOffset.Dz = -dzendbolt;

                boltArray.AddBoltDistX(distanciaentrefurosx);
                boltArray.AddBoltDistY(distanciaentrefurosy);

                boltArray.Hole1 = true;
                boltArray.Hole2 = true;
                boltArray.Hole3 = true;
                boltArray.Hole4 = true;
                boltArray.Hole5 = true;
                boltArray.HoleType = BoltHoleTypeEnum.HOLE_TYPE_NO_HOLE;

                if (!boltArray.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir parafusos do Lado Direito (Madre / Elo).";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir parafusos do Lado Direito (Madre / Elo).");
                }

                var boltArray2 = new BoltArray
                {
                    PartToBoltTo = beam,
                    PartToBeBolted = beam,
                    BoltSize = boltSize,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Tolerance = 2.0,
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray2.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray2.SecondPosition = new Point(endPoint.X, endPoint.Y + deslocamentoY, endPoint.Z);

                boltArray2.StartPointOffset.Dx = dxstartbolt;
                boltArray2.EndPointOffset.Dx = dxendbolt;

                boltArray2.StartPointOffset.Dz = -dzstartbolt;
                boltArray2.EndPointOffset.Dz = -dzendbolt;

                boltArray2.AddBoltDistX(distanciaentrefurosx);
                boltArray2.AddBoltDistY(distanciaentrefurosy);

                boltArray2.SlottedHoleX = 0;
                boltArray2.SlottedHoleY = 14;

                if (!boltArray2.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir furos do Lado Direito da Madre!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Direito da Madre!");
                }
                var boltArray3 = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray3.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray3.SecondPosition = new Point(endPoint.X, endPoint.Y + deslocamentoY, endPoint.Z);

                boltArray3.StartPointOffset.Dx = dxstartbolt;
                boltArray3.EndPointOffset.Dx = dxendbolt;

                boltArray3.StartPointOffset.Dz = -dzstartbolt;
                boltArray3.EndPointOffset.Dz = -dzendbolt;


                boltArray3.AddBoltDistX(distanciaentrefurosx);
                boltArray3.AddBoltDistY(distanciaentrefurosy);

                boltArray3.Hole1 = true;
                boltArray3.SlottedHoleX = 14;
                boltArray3.SlottedHoleY = 0;


                if (!boltArray3.Insert())
                {
                    labelinformacao.Text = ("Erro ao inserir furos do Lado Direito do Elo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Direito do Elo!");
                }

                myModel.CommitChanges();
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar todos os parafusos do Lado Direito dos Elos: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar todos os parafusos do Lado Direito dos Elos!");
            }
        }

        private void GroupElementsC2(PolyBeam polyBeam, Beam beam)
        {
            try
            {
                var assembly = beam.GetAssembly();
                assembly.Add(polyBeam);
                if (!assembly.Modify())
                {
                    labelinformacao.Text = ("Erro ao agrupar os elementos!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao agrupar os elementos!");
                }
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao agrupar elementos: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao agrupar os elementos!");
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////// Madres em Z Frente //////////////////////////////////////////////////////////////////////////////////////

        private void ExecuteMacroZ2()
        {
            string perfilmadre = comboBoxMadrePerfil.SelectedItem?.ToString();
            int LarguraChapa = 0;
            double afastamento = Convert.ToDouble(numericUpDownAfastamento.Value) / 2;
            Color corSelecionada = (Color)comboBoxCoresElos.SelectedItem;
            string MaterialElo = comboBoxMaterialElo.SelectedItem?.ToString();
            Color corSelecionadaMadre = (Color)comboBoxCorMadre.SelectedItem;

            string MaterialMadre = comboBoxMaterialMadre.SelectedItem?.ToString();
            int boltSize = 12;
            string Chapatipo = "";

            int TamExtraComp = 28;
            int TamExtraComp2 = 0;
            int TamExtraAltura1 = 0;
            int TamExtraAltura2 = 0;
            int TamExtraAltura3 = 0;

            string corSelecionadaReal = null;

            if (corSelecionada == Color.Black)
            {
                corSelecionadaReal = "0";
            }
            else if (corSelecionada == Color.Gray)
            {
                corSelecionadaReal = "1";
            }
            else if (corSelecionada == Color.Brown)
            {
                corSelecionadaReal = "2";
            }
            else if (corSelecionada == Color.Green)
            {
                corSelecionadaReal = "3";
            }
            else if (corSelecionada == Color.DarkBlue)
            {
                corSelecionadaReal = "4";
            }
            else if (corSelecionada == Color.FromArgb(64, 224, 208))
            {
                corSelecionadaReal = "5";
            }
            else if (corSelecionada == Color.Yellow)
            {
                corSelecionadaReal = "6";
            }
            else if (corSelecionada == Color.Purple)
            {
                corSelecionadaReal = "7";
            }
            else if (corSelecionada == Color.Brown)
            {
                corSelecionadaReal = "8";
            }

            string corSelecionadaRealMadre = null;

            if (corSelecionadaMadre == Color.Black)
            {
                corSelecionadaRealMadre = "0";
            }
            else if (corSelecionadaMadre == Color.Gray)
            {
                corSelecionadaRealMadre = "1";
            }
            else if (corSelecionadaMadre == Color.Brown)
            {
                corSelecionadaRealMadre = "2";
            }
            else if (corSelecionadaMadre == Color.Green)
            {
                corSelecionadaRealMadre = "3";
            }
            else if (corSelecionadaMadre == Color.DarkBlue)
            {
                corSelecionadaRealMadre = "4";
            }
            else if (corSelecionadaMadre == Color.FromArgb(64, 224, 208))
            {
                corSelecionadaRealMadre = "5";
            }
            else if (corSelecionadaMadre == Color.Yellow)
            {
                corSelecionadaRealMadre = "6";
            }
            else if (corSelecionadaMadre == Color.Purple)
            {
                corSelecionadaRealMadre = "7";
            }
            else if (corSelecionadaMadre == Color.Brown)
            {
                corSelecionadaRealMadre = "8";
            }

            if (perfilmadre.StartsWith("C140") || perfilmadre.StartsWith("Z140"))
            {
                Chapatipo = "Tipo 1";
                TamExtraAltura3 = 34;
                LarguraChapa = 6;
            }
            else if (perfilmadre.StartsWith("C170") || perfilmadre.StartsWith("Z170"))
            {
                Chapatipo = "Tipo 1";
                TamExtraAltura3 = 49;
                LarguraChapa = 6;
            }
            else if (perfilmadre.StartsWith("C200") || perfilmadre.StartsWith("Z200"))
            {
                Chapatipo = "Tipo 1";
                TamExtraAltura3 = 64;
                LarguraChapa = 6;
            }
            else if (perfilmadre.StartsWith("C240") || perfilmadre.StartsWith("Z240"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 60;
                LarguraChapa = 8;
            }
            else if (perfilmadre.StartsWith("C250") || perfilmadre.StartsWith("Z250"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 60;
                LarguraChapa = 8;
            }
            else if (perfilmadre.StartsWith("C270") || perfilmadre.StartsWith("Z270"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 75;
                LarguraChapa = 8;
            }
            else if (perfilmadre.StartsWith("C300") || perfilmadre.StartsWith("Z300"))
            {
                Chapatipo = "Tipo 2";
                TamExtraAltura3 = 90;
                LarguraChapa = 8;
            }

            if (Chapatipo == "Tipo 1")
            {
                TamExtraComp2 = 55;
                TamExtraAltura1 = 29;
                TamExtraAltura2 = 72;
            }
            else if (Chapatipo == "Tipo 2")
            {
                TamExtraComp2 = 65;
                TamExtraAltura1 = 50;
                TamExtraAltura2 = 120;
            }

            int chapacomp = TamExtraComp + TamExtraComp2 + TamExtraComp;
            double deslocamentoZ = TamExtraAltura1 + TamExtraAltura2 + TamExtraAltura3;
            double deslocamentoY = 60;

            var myModel = new Model();

            label3.Text = TamExtraAltura1.ToString();
            label4.Text = TamExtraAltura2.ToString();
            label5.Text = TamExtraAltura3.ToString();
            label9.Text = deslocamentoZ.ToString();
            label12.Text = TamExtraComp2.ToString();
            label14.Text = LarguraChapa.ToString();
            label15.Text = Chapatipo;
            label16.Text = chapacomp.ToString();

            label9.Visible = true;
            CHA.Visible = true;
            esterisco.Visible = true;



            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = "Falha ao conectar ao modelo Tekla Structures.";
                return;
            }

            try
            {
                var picker = new Picker();
                labelinformacao.Text = "Selecione as vigas para as Madres.";
                var selectedObjects = picker.PickObjects(Picker.PickObjectsEnum.PICK_N_OBJECTS, "Selecione as vigas para as Madres.");

                if (selectedObjects.GetSize() == 0)
                {
                    labelinformacao.Text = "Nenhuma viga foi selecionada!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Nenhuma viga foi selecionada!");
                    return;
                }

                var selectedBeams = new List<Beam>();

                while (selectedObjects.MoveNext())
                {
                    if (selectedObjects.Current is Beam beam)
                        selectedBeams.Add(beam);
                }

                labelinformacao.Text = "Selecione o ponto de referência (altura e lateral) na primeira viga.";
                Point pontoReferencia = picker.PickPoint("Selecione o ponto de referência (altura e lateral) na primeira viga.");

                var points = selectedBeams.Select(beam =>
                {
                    var centro = GetCenterPointZ2(beam);
                    return new Point(centro.X, pontoReferencia.Y, pontoReferencia.Z);
                }).ToList();

                if (points.Count < 2)
                {
                    labelinformacao.Text = "Pontos insuficientes!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Pontos insuficientes!");
                    return;
                }

                var elementosCriados = new List<(Point BasePoint, PolyBeam Chapa, Beam VigaCriada, Beam VigaSelecionada)>();

                for (int i = 0; i < points.Count - 1; i++)
                {
                    var currentPoint = points[i];
                    var nextPoint = points[i + 1];

                    double dxStart = 0;
                    double dxEnd = 0;
                    int total = points.Count;

                    if (total == 2)
                    {
                        dxStart = -Convert.ToDouble(numericUpDownafastamentoEsq.Value);
                        dxEnd = Convert.ToDouble(numericUpDownafastamentoDto.Value);
                    }
                    else if (i == 0)
                    {
                        dxStart = -Convert.ToDouble(numericUpDownafastamentoEsq.Value);
                        dxEnd = -afastamento;
                    }
                    else if (i == total - 2)
                    {
                        dxStart = afastamento;
                        dxEnd = Convert.ToDouble(numericUpDownafastamentoDto.Value);
                    }
                    else
                    {
                        dxStart = afastamento;
                        dxEnd = -afastamento;
                    }

                    var vigaCriada = CreateProfileBetweenPointsZ2(currentPoint, nextPoint, perfilmadre, MaterialMadre, corSelecionadaRealMadre, dxStart, dxEnd);
                    var chapa = CreatePolyBeamPlateZ2(currentPoint, deslocamentoZ, deslocamentoY, chapacomp, LarguraChapa, corSelecionadaReal, MaterialElo);
                    var vigaSelecionadaObj = selectedBeams[i];

                    if (vigaCriada != null && chapa != null && vigaSelecionadaObj != null)
                    {
                        CreateBoltPlateVigaZ2(chapa, vigaSelecionadaObj, deslocamentoZ, deslocamentoY, deslocamentoY / 2, deslocamentoY / 2, 50, boltSize);
                        GroupElementsZ2(chapa, vigaSelecionadaObj);
                        elementosCriados.Add((currentPoint, chapa, vigaCriada, vigaSelecionadaObj));
                    }
                }

                var ultimaMadreReal = elementosCriados.Last().VigaCriada;
                var ultimaVigaSelecionada = selectedBeams.LastOrDefault();
                var chapaUltima = CreatePolyBeamPlateZ2(points.Last(), deslocamentoZ, deslocamentoY, chapacomp, LarguraChapa, corSelecionadaReal, MaterialElo);

                if (chapaUltima != null && ultimaVigaSelecionada != null)
                {
                    CreateBoltPlateVigaZ2(
                        chapaUltima,
                        ultimaVigaSelecionada,
                        deslocamentoZ,
                        deslocamentoY,
                        deslocamentoY / 2,
                        deslocamentoY / 2,
                        50,
                        boltSize
                    );
                    GroupElementsZ2(chapaUltima, ultimaVigaSelecionada);
                    elementosCriados.Add((points.Last(), chapaUltima, ultimaMadreReal, ultimaVigaSelecionada));
                }

                var primeiraMadre = elementosCriados.First().VigaCriada;

                for (int i = 0; i < elementosCriados.Count; i++)
                {
                    var elemento = elementosCriados[i];

                    double dxstartbolt = TamExtraAltura1;
                    double dxendbolt = TamExtraAltura1;
                    double distanciaentrefurosx = TamExtraAltura2;
                    double dzstartbolt = 0;
                    double dzendbolt = 0;
                    int distanciaentrefurosy = 0;

                    bool isFirst = (i == 0);
                    bool isLast = (i == elementosCriados.Count - 1);

                    if (isFirst)
                    {
                        distanciaentrefurosy = TamExtraComp2;
                        CreateBoltsPlateVigaLeftZ2(elemento.Chapa, primeiraMadre, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsZ2(elemento.Chapa, primeiraMadre);
                    }
                    else if (isLast)
                    {
                        distanciaentrefurosy = TamExtraComp2;
                        CreateBoltsPlateVigaRightZ2(elemento.Chapa, ultimaMadreReal, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsZ2(elemento.Chapa, ultimaMadreReal);
                    }
                    else
                    {
                        distanciaentrefurosy = 0;
                        dzstartbolt = (double)TamExtraComp2 / 2; ;
                        dzendbolt = (double)TamExtraComp2 / 2; ;

                        var madreEsquerda = elementosCriados[i].VigaCriada;
                        var madreDireita = elementosCriados[i -1].VigaCriada;

                        CreateBoltsPlateVigaLeftZ2(elemento.Chapa, madreEsquerda, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsZ2(elemento.Chapa, madreEsquerda);

                        CreateBoltsPlateVigaRightZ2(elemento.Chapa, madreDireita, deslocamentoZ, deslocamentoY,
                            dxstartbolt, dxendbolt, dzstartbolt, dzendbolt, distanciaentrefurosx, distanciaentrefurosy, boltSize);
                        GroupElementsZ2(elemento.Chapa, madreDireita);
                    }
                }

                myModel.CommitChanges();
                labelinformacao.Text = "Componentes inseridos com sucesso!";
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Componentes inseridos com sucesso!");
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ("Erro: " + ex.Message + " Por Favor , Tente Novamente!");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro por Favor , Tente Novamente!");
            }
        }

        private Point GetCenterPointZ2(Beam beam)
        {
            var start = beam.StartPoint;
            var end = beam.EndPoint;

            return new Point(
                (start.X + end.X) / 2.0,
                (start.Y + end.Y) / 2.0,
                (start.Z + end.Z) / 2.0
            );
        }

        private Beam CreateProfileBetweenPointsZ2(Point startPoint, Point endPoint, string profileString, string MaterialMadre, string corSelecionadaRealMadre, double dxStart, double dxEnd)
        {
            try
            {
                var beam = new Beam
                {
                    StartPoint = startPoint,
                    EndPoint = endPoint,
                    Profile = { ProfileString = profileString },
                    Material = { MaterialString = MaterialMadre },
                    Class = corSelecionadaRealMadre,
                    Name = "Madre C",
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.TOP,
                        Depth = Position.DepthEnum.FRONT
                    },
                    StartPointOffset = new Offset { Dx = dxStart },
                    EndPointOffset = new Offset { Dx = dxEnd }
                };

                if (beam.Insert())
                    return beam;

                labelinformacao.Text = "Falha ao inserir as Madres criada.";
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar as Madres!");
                return null;
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar as Madres!  {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar as Madres!");
                return null;
            }
        }

        private PolyBeam CreatePolyBeamPlateZ2(Point startPoint, double deslocamentoZ, double deslocamentoY, int chapacomp, int LarguraChapa, string corSelecionadaReal, string MaterialElo)
        {
            try
            {
                var polyBeam = new PolyBeam
                {
                    Profile = new Profile { ProfileString = $"CHA{LarguraChapa}*{chapacomp}" },
                    Material = new Material { MaterialString = MaterialElo },
                    Class = corSelecionadaReal,
                    Name = "Elo",
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.LEFT,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    }
                };

                polyBeam.Contour.ContourPoints.Add(new ContourPoint(new Point(startPoint.X, startPoint.Y, startPoint.Z + deslocamentoZ), null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(startPoint, null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(new Point(startPoint.X, startPoint.Y + deslocamentoY, startPoint.Z), null));

                if (polyBeam.Insert())
                    return polyBeam;

                labelinformacao.Text = "Erro ao inserir os Elos!";
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir os Elos!");
                return null;
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao inserir os Elos! {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir os Elos!");
                return null;
            }
        }

        private void CreateBoltPlateVigaZ2(PolyBeam polyBeam, Beam beam, double deslocamentoZ, double deslocamentoY, double dxstartbolt, double dxendbolt, double distanciaentrefuros, double boltSize)
        {
            var myModel = new Model();

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = ("Falha ao conectar ao modelo Tekla Structures.");
                return;
            }

            try
            {
                if (polyBeam.Contour.ContourPoints.Count < 2)
                {
                    labelinformacao.Text = ("Os Elos não possui pontos suficientes para criar parafusos entre a viga e elo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Os Elos não possui pontos suficientes para criar parafusos entre a viga e elo!");
                    return;
                }

                var startPoint = (ContourPoint)polyBeam.Contour.ContourPoints[0];
                var endPoint = (ContourPoint)polyBeam.Contour.ContourPoints[polyBeam.Contour.ContourPoints.Count - 1];

                var boltArray = new BoltArray
                {
                    PartToBoltTo = beam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = true,
                    Washer1 = true,
                    Washer2 = true,
                    Nut1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.FRONT,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z - deslocamentoZ);
                boltArray.SecondPosition = new Point(endPoint.X, endPoint.Y, endPoint.Z);

                boltArray.StartPointOffset.Dx = dxstartbolt;
                boltArray.EndPointOffset.Dx = dxendbolt;

                boltArray.AddBoltDistX(0);
                boltArray.AddBoltDistY(distanciaentrefuros);

                boltArray.Hole1 = true;
                boltArray.SlottedHoleX = 14;
                boltArray.SlottedHoleY = 0;

                if (!boltArray.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir parafusos entre a viga e elo!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir parafusos entre a viga e elo!");
                }

                myModel.CommitChanges();
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar parafusos entre a viga e elo: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar parafusos entre a viga e elo!");
            }
        }

        private void CreateBoltsPlateVigaLeftZ2(PolyBeam polyBeam, Beam beam, double deslocamentoZ, double deslocamentoY, double dxstartbolt, double dxendbolt, double dzstartbolt, double dzendbolt, double distanciaentrefurosx, int distanciaentrefurosy, double boltSize)
        {
            var myModel = new Model();

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = "Falha ao conectar ao modelo Tekla Structures.";
                return;
            }

            try
            {
                if (polyBeam.Contour.ContourPoints.Count < 2)
                {
                    labelinformacao.Text = ("Os Elos não possui pontos suficientes para criar parafusos do Lado Esquerdo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Os Elos não possui pontos suficientes para criar parafusos do Lado Esquerdo!");
                    return;
                }

                var startPoint = (ContourPoint)polyBeam.Contour.ContourPoints[0];
                var endPoint = (ContourPoint)polyBeam.Contour.ContourPoints[polyBeam.Contour.ContourPoints.Count - 1];

                var boltArray = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = true,
                    Washer1 = true,
                    Nut1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray.SecondPosition = new Point(endPoint.X, endPoint.Y - deslocamentoY, endPoint.Z);

                boltArray.StartPointOffset.Dx = dxstartbolt;
                boltArray.EndPointOffset.Dx = dxendbolt;

                boltArray.StartPointOffset.Dz = dzstartbolt;
                boltArray.EndPointOffset.Dz = dzendbolt;

                boltArray.AddBoltDistX(distanciaentrefurosx);
                boltArray.AddBoltDistY(distanciaentrefurosy);

                boltArray.Hole1 = true;
                boltArray.Hole2 = true;
                boltArray.Hole3 = true;
                boltArray.Hole4 = true;
                boltArray.Hole5 = true;
                boltArray.HoleType = BoltHoleTypeEnum.HOLE_TYPE_NO_HOLE;

                if (!boltArray.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir parafusos do Lado Esquerdo da (Madre / Elo).";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir parafusos do Lado Esquerdo da (Madre / Elo).");
                }

                var boltArray2 = new BoltArray
                {
                    PartToBoltTo = beam,
                    PartToBeBolted = beam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray2.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray2.SecondPosition = new Point(endPoint.X, endPoint.Y - deslocamentoY, endPoint.Z);

                boltArray2.StartPointOffset.Dx = dxstartbolt;
                boltArray2.EndPointOffset.Dx = dxendbolt;

                boltArray2.StartPointOffset.Dz = dzstartbolt;
                boltArray2.EndPointOffset.Dz = dzendbolt;


                boltArray2.AddBoltDistX(distanciaentrefurosx);
                boltArray2.AddBoltDistY(distanciaentrefurosy);

                boltArray2.Hole1 = true;
                boltArray2.SlottedHoleX = 0;
                boltArray2.SlottedHoleY = 14;


                if (!boltArray2.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir furos do Lado Esquerdo da Madre!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Esquerdo da Madre!");
                }

                var boltArray3 = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray3.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray3.SecondPosition = new Point(endPoint.X, endPoint.Y - deslocamentoY, endPoint.Z);

                boltArray3.StartPointOffset.Dx = dxstartbolt;
                boltArray3.EndPointOffset.Dx = dxendbolt;

                boltArray3.StartPointOffset.Dz = dzstartbolt;
                boltArray3.EndPointOffset.Dz = dzendbolt;


                boltArray3.AddBoltDistX(distanciaentrefurosx);
                boltArray3.AddBoltDistY(distanciaentrefurosy);

                boltArray3.Hole1 = true;
                boltArray3.SlottedHoleX = 14;
                boltArray3.SlottedHoleY = 0;


                if (!boltArray3.Insert())
                {
                    labelinformacao.Text = ("Erro ao inserir furos do Lado Esquerdo do Elo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Esquerdo do Elo!");
                }

                myModel.CommitChanges();
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar todos os parafusos do Lado Esquerdo dos Elos: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar todos os parafusos do Lado Esquerdo dos Elos!");
            }
        }

        private void CreateBoltsPlateVigaRightZ2(PolyBeam polyBeam, Beam beam, double deslocamentoZ, double deslocamentoY, double dxstartbolt, double dxendbolt, double dzstartbolt, double dzendbolt, double distanciaentrefurosx, int distanciaentrefurosy, double boltSize)
        {
            var myModel = new Model();

            if (!myModel.GetConnectionStatus())
            {
                labelinformacao.Text = ("Falha ao conectar ao modelo Tekla Structures.");
                return;
            }

            try
            {
                if (polyBeam.Contour.ContourPoints.Count < 2)
                {
                    labelinformacao.Text = ("Os Elos não possui pontos suficientes para criar parafusos do Lado Direito!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Os Elos não possui pontos suficientes para criar parafusos do Lado Direito!");
                    return;
                }

                var startPoint = (ContourPoint)polyBeam.Contour.ContourPoints[0];
                var endPoint = (ContourPoint)polyBeam.Contour.ContourPoints[polyBeam.Contour.ContourPoints.Count - 1];

                var boltArray = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = true,
                    Washer1 = true,
                    Nut1 = true,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray.SecondPosition = new Point(endPoint.X, endPoint.Y - deslocamentoY, endPoint.Z);

                boltArray.StartPointOffset.Dx = dxstartbolt;
                boltArray.EndPointOffset.Dx = dxendbolt;

                boltArray.StartPointOffset.Dz = -dzstartbolt;
                boltArray.EndPointOffset.Dz = -dzendbolt;

                boltArray.AddBoltDistX(distanciaentrefurosx);
                boltArray.AddBoltDistY(distanciaentrefurosy);

                boltArray.Hole1 = true;
                boltArray.Hole2 = true;
                boltArray.Hole3 = true;
                boltArray.Hole4 = true;
                boltArray.Hole5 = true;
                boltArray.HoleType = BoltHoleTypeEnum.HOLE_TYPE_NO_HOLE;

                if (!boltArray.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir parafusos do Lado Direito (Madre / Elo).";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir parafusos do Lado Direito (Madre / Elo).");
                }

                var boltArray2 = new BoltArray
                {
                    PartToBoltTo = beam,
                    PartToBeBolted = beam,
                    BoltSize = boltSize,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Tolerance = 2.0,
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray2.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray2.SecondPosition = new Point(endPoint.X, endPoint.Y - deslocamentoY, endPoint.Z);

                boltArray2.StartPointOffset.Dx = dxstartbolt;
                boltArray2.EndPointOffset.Dx = dxendbolt;

                boltArray2.StartPointOffset.Dz = -dzstartbolt;
                boltArray2.EndPointOffset.Dz = -dzendbolt;

                boltArray2.AddBoltDistX(distanciaentrefurosx);
                boltArray2.AddBoltDistY(distanciaentrefurosy);

                boltArray2.SlottedHoleX = 0;
                boltArray2.SlottedHoleY = 14;

                if (!boltArray2.Insert())
                {
                    labelinformacao.Text = "Erro ao inserir furos do Lado Direito da Madre!";
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Direito da Madre!");
                }
                var boltArray3 = new BoltArray
                {
                    PartToBoltTo = polyBeam,
                    PartToBeBolted = polyBeam,
                    BoltSize = boltSize,
                    Tolerance = 2.0,
                    BoltStandard = "EN-15048 (ISO4017)-8.8",
                    Bolt = false,
                    Washer1 = false,
                    Washer2 = false,
                    Washer3 = false,
                    Nut1 = false,
                    Hole1 = true,
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.MIDDLE,
                        Rotation = Position.RotationEnum.BELOW,
                        Depth = Position.DepthEnum.MIDDLE
                    },
                };

                boltArray3.FirstPosition = new Point(startPoint.X, startPoint.Y, startPoint.Z);
                boltArray3.SecondPosition = new Point(endPoint.X, endPoint.Y - deslocamentoY, endPoint.Z);

                boltArray3.StartPointOffset.Dx = dxstartbolt;
                boltArray3.EndPointOffset.Dx = dxendbolt;

                boltArray3.StartPointOffset.Dz = -dzstartbolt;
                boltArray3.EndPointOffset.Dz = -dzendbolt;


                boltArray3.AddBoltDistX(distanciaentrefurosx);
                boltArray3.AddBoltDistY(distanciaentrefurosy);

                boltArray3.Hole1 = true;
                boltArray3.SlottedHoleX = 14;
                boltArray3.SlottedHoleY = 0;


                if (!boltArray3.Insert())
                {
                    labelinformacao.Text = ("Erro ao inserir furos do Lado Direito do Elo!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir furos do Lado Direito do Elo!");
                }

                myModel.CommitChanges();
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao criar todos os parafusos do Lado Direito dos Elos: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao criar todos os parafusos do Lado Direito dos Elos!");
            }
        }

        private void GroupElementsZ2(PolyBeam polyBeam, Beam beam)
        {
            try
            {
                var assembly = beam.GetAssembly();
                assembly.Add(polyBeam);
                if (!assembly.Modify())
                {
                    labelinformacao.Text = ("Erro ao agrupar os elementos!");
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao agrupar os elementos!");
                }
            }
            catch (Exception ex)
            {
                labelinformacao.Text = ($"Erro ao agrupar elementos: {ex.Message}");
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao agrupar os elementos!");
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////// Unir Madres //////////////////////////////////////////////////////////////////////////////////////

        private void UnirMadres()
        {
            Model model = new Model();

            SetCustomUCSFromBeam(); //Reposicionar o UCS para a Viga

            if (!model.GetConnectionStatus())
            {
                labelinformacao.Text = "Erro: Não foi possível conectar ao modelo Tekla.";
                return;
            }

            try
            {
                Picker picker = new Picker();
                var pickedBeams = picker.PickObjects(Picker.PickObjectsEnum.PICK_N_OBJECTS, "Selecione as duas Madres que se vão Unir");
                List<Beam> vigasSelecionadas = new List<Beam>();

                while (pickedBeams.MoveNext())
                {
                    if (pickedBeams.Current is Beam beam)
                        vigasSelecionadas.Add(beam);
                }

                if (vigasSelecionadas.Count != 2)
                {
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Você deve selecionar exatamente duas vigas!");
                    labelinformacao.Text = "Você deve selecionar exatamente duas vigas!";
                    return;
                }

                Beam primeiraViga = vigasSelecionadas[0];
                Beam segundaViga = vigasSelecionadas[1];

                var pickedPolyBeam1 = picker.PickObject(Picker.PickObjectEnum.PICK_ONE_OBJECT, "Selecione o Elo entre as Madres!");
                labelinformacao.Text = "Selecione o Elo entre as Madres!";
                if (pickedPolyBeam1 == null || !(pickedPolyBeam1 is PolyBeam polyBeam1))
                {
                    labelinformacao.Text = "Erro: Nenhum Elo entre Madres selecionado!";
                    return;
                }

                var pickedPolyBeam2 = picker.PickObject(Picker.PickObjectEnum.PICK_ONE_OBJECT, "Selecione o proximo Elo aseguir!");
                labelinformacao.Text = "Selecione o proximo Elo aseguir!";
                if (pickedPolyBeam2 == null || !(pickedPolyBeam2 is PolyBeam polyBeam2))
                {
                    labelinformacao.Text = "Erro: Nenhuma Elo foi selecionado.";
                    return;
                }

                string perfil = polyBeam1.Profile.ProfileString.ToUpper();
                double distanciay = 0;
                double distanciax = 0;

                switch (perfil)
                {
                    case "CHA6*111":
                        distanciay = 55;
                        distanciax = 72;
                        break;
                    case "CHA8*121":
                        distanciay = 65;
                        distanciax = 120;
                        break;
                    default:
                        throw new ArgumentException($"Perfil '{perfil}' não reconhecido para definir distâncias de furos.");
                }

                double comprimentoViga2 = CalcularComprimento(segundaViga.StartPoint, segundaViga.EndPoint);
                Vector direction = GetNormalizedDirection(primeiraViga.StartPoint, primeiraViga.EndPoint);

                primeiraViga.EndPoint.X += direction.X * comprimentoViga2;
                primeiraViga.EndPoint.Y += direction.Y * comprimentoViga2;
                primeiraViga.EndPoint.Z += direction.Z * comprimentoViga2;

                if (checkBoxUltimaMadre.Checked)
                {
                    double deslocamento = Convert.ToDouble(numericUpDownafastamentoDto.Value);
                    primeiraViga.EndPoint.X += direction.X * deslocamento;
                    primeiraViga.EndPoint.Y += direction.Y * deslocamento;
                    primeiraViga.EndPoint.Z += direction.Z * deslocamento;
                }

                primeiraViga.Modify();
                segundaViga.Delete();

                ModificarSegundoFuro(primeiraViga, distanciay);
                CopiarFuroDaPolyBeam(polyBeam2, primeiraViga, distanciay, distanciax);

                model.CommitChanges();
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("União concluída com sucesso!");
                labelinformacao.Text = "União concluída com sucesso!";
            }
            catch (Exception ex)
            {
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro, Tente novamente a União");
                labelinformacao.Text = "Erro: " + ex.Message;
            }

            ResetToGlobalUCS(); //Reposicionar o UCS para o Global
        }

        private void ModificarSegundoFuro(Beam viga, double distanciay)
        {
            var model = new Model();
            var selector = model.GetModelObjectSelector();
            var boltArrays = new List<(BoltArray bolt, double proj)>();
            Point start = viga.StartPoint;
            Point end = viga.EndPoint;
            Vector direction = new Vector(end.X - start.X, end.Y - start.Y, end.Z - start.Z);
            double magnitude = Math.Sqrt(direction.X * direction.X + direction.Y * direction.Y + direction.Z * direction.Z);
            direction.X /= magnitude;
            direction.Y /= magnitude;
            direction.Z /= magnitude;

            var objetos = selector.GetAllObjectsWithType(TSM.ModelObject.ModelObjectEnum.BOLT_ARRAY);

            while (objetos.MoveNext())
            {
                if (objetos.Current is BoltArray ba)
                {
                    if (ba.PartToBoltTo.Identifier.ID != viga.Identifier.ID || ba.PartToBeBolted.Identifier.ID != viga.Identifier.ID)
                        continue;

                    Point centro = new Point(
                        (ba.FirstPosition.X + ba.SecondPosition.X) / 2.0,
                        (ba.FirstPosition.Y + ba.SecondPosition.Y) / 2.0,
                        (ba.FirstPosition.Z + ba.SecondPosition.Z) / 2.0
                    );

                    Vector vetorAteCentro = new Vector(
                        centro.X - start.X,
                        centro.Y - start.Y,
                        centro.Z - start.Z
                    );

                    double projecao = vetorAteCentro.X * direction.X +
                                      vetorAteCentro.Y * direction.Y +
                                      vetorAteCentro.Z * direction.Z;

                    boltArrays.Add((ba, projecao));
                }
            }

            if (boltArrays.Count >= 2)
            {
                var ordered = boltArrays.OrderBy(b => b.proj).ToList();
                var segundo = ordered[1].bolt;
                segundo.AddBoltDistY(distanciay);
                segundo.StartPointOffset.Dz = 0;
                segundo.EndPointOffset.Dz = 0;

                if (segundo.Modify())
                {
                    model.CommitChanges();
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Furos do Meio inseridos com sucesso.");
                    labelinformacao.Text = "Furos do Meio inseridos com sucesso.";
                }
                else
                {
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Falha ao modificar os Furos do Meio!");
                    labelinformacao.Text = "Falha ao modificar os Furos do Meio!";
                }
            }
            else
            {
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Menos de 2 conjuntos de parafusos encontrados.");
                labelinformacao.Text = "Menos de 2 conjuntos de parafusos encontrados.";
            }
        }

        private double CalcularComprimento(Point start, Point end)
        {
            double dx = end.X - start.X;
            double dy = end.Y - start.Y;
            double dz = end.Z - start.Z;
            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        private void CopiarFuroDaPolyBeam(PolyBeam polyBeam, Beam beam, double distanciay, double distanciax)
        {
            var model = new Model();
            var selector = model.GetModelObjectSelector();
            var objetos = selector.GetAllObjectsWithType(Tekla.Structures.Model.ModelObject.ModelObjectEnum.BOLT_ARRAY);
            double deslocamentoDx = 28;

            BoltArray boltOriginal = null;

            while (objetos.MoveNext())
            {
                if (objetos.Current is BoltArray ba &&
                    ba.PartToBoltTo.Identifier.ID == polyBeam.Identifier.ID)
                {
                    boltOriginal = ba;
                    break;
                }
            }

            if (boltOriginal == null)
            {
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Nenhum conjunto de furos encontrado!");
                labelinformacao.Text = "Nenhum conjunto de furos encontrado!";
                return;
            }

            Point ponto1 = boltOriginal.FirstPosition;
            Point ponto2 = boltOriginal.SecondPosition;

            var boltArray2 = new BoltArray
            {
                PartToBoltTo = beam,
                PartToBeBolted = beam,
                BoltSize = 14,
                Tolerance = 2.0,
                BoltStandard = "EN-15048 (ISO4017)-8.8",
                Bolt = false,
                Washer1 = false,
                Washer2 = false,
                Washer3 = false,
                Nut1 = false,
                Hole1 = true,
                Position = new Position
                {
                    Plane = Position.PlaneEnum.MIDDLE,
                    Rotation = Position.RotationEnum.TOP,
                    Depth = Position.DepthEnum.MIDDLE
                },
                FirstPosition = ponto1,
                SecondPosition = ponto2,
                SlottedHoleX = 0,
                SlottedHoleY = 14
            };

            boltArray2.AddBoltDistX(distanciax);

            if (checkBoxUltimaMadre.Checked)
            {
                boltArray2.AddBoltDistY(distanciay);
                boltArray2.StartPointOffset = new Offset { Dx = deslocamentoDx, Dy = 0, Dz = 0 };
                boltArray2.EndPointOffset = new Offset { Dx = deslocamentoDx, Dy = 0, Dz = 0 };
            }
            else
            {
                boltArray2.AddBoltDistY(0);
                double deslocamentoZ = distanciay / 2;
                boltArray2.StartPointOffset = new Offset { Dx = deslocamentoDx, Dy = 0, Dz = deslocamentoZ };
                boltArray2.EndPointOffset = new Offset { Dx = deslocamentoDx, Dy = 0, Dz = deslocamentoZ };
            }

            if (boltArray2.Insert())
            {
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Furos Finais inserido com sucesso.");
                labelinformacao.Text = "Furos Finais inserido com sucesso.";
            }
            else
            {
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Erro ao inserir os furos Finais na Madre!");
                labelinformacao.Text = "Erro ao inserir os furos Finais na Madre!";

            }
        }

        private Vector GetNormalizedDirection(Point start, Point end)
        {
            var direction = new Vector(end.X - start.X, end.Y - start.Y, end.Z - start.Z);
            double magnitude = Math.Sqrt(direction.X * direction.X + direction.Y * direction.Y + direction.Z * direction.Z);
            if (magnitude == 0) return new Vector(0, 0, 0);
            direction.X /= magnitude;
            direction.Y /= magnitude;
            direction.Z /= magnitude;
            return direction;
        }

        ////////////////////////////////////////////////////////////////////////////////////////// Tirantes  //////////////////////////////////////////////////////////////////////////////////////

        private void CriarTiranteComPolyBeam()
        {
            Model model = new Model();

            if (!model.GetConnectionStatus())
            {
                Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Não foi possível conectar ao modelo Tekla!");
                labelinformacao.Text = "Não foi possível conectar ao modelo Tekla!";
                return;
            }

            try
            {
                Picker picker = new Picker();
                var pickedObjects = picker.PickObjects(Picker.PickObjectsEnum.PICK_N_OBJECTS, "Selecione duas vigas");

                List<Beam> vigasSelecionadas = new List<Beam>();
                while (pickedObjects.MoveNext())
                {
                    if (pickedObjects.Current is Beam beam)
                        vigasSelecionadas.Add(beam);
                }

                if (vigasSelecionadas.Count != 2)
                {
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Você deve selecionar exatamente duas vigas!");
                    labelinformacao.Text = "Você deve selecionar exatamente duas vigas!";
                    return;
                }

                Beam viga1 = vigasSelecionadas[0];
                Beam viga2 = vigasSelecionadas[1];

                Point ponto1 = new Point(
                                        (viga1.StartPoint.X + viga1.EndPoint.X) / 2.0,
                                        (viga1.StartPoint.Y + viga1.EndPoint.Y) / 2.0,
                                        (viga1.StartPoint.Z + viga1.EndPoint.Z) / 2.0
                                    );

                Point ponto2 = new Point(
                                        (viga2.StartPoint.X + viga2.EndPoint.X) / 2.0,
                                        (viga2.StartPoint.Y + viga2.EndPoint.Y) / 2.0,
                                        (viga2.StartPoint.Z + viga2.EndPoint.Z) / 2.0
                                    );


                Vector direction = new Vector(ponto2.X - ponto1.X, ponto2.Y - ponto1.Y, ponto2.Z - ponto1.Z);
                double comprimento = Math.Sqrt(direction.X * direction.X + direction.Y * direction.Y + direction.Z * direction.Z);

                // Normaliza o vetor direção
                direction.Normalize();

                // Parâmetros da seção tipo "C"
                double aba = 25.0;
                double alma = 80.0;

                // Gera os pontos baseados no plano local (esquerda, frente, atrás)
                // Usaremos vetor perpendicular arbitrário para altura (alma)
                Vector altura = new Vector(0, 0, 1);
                Vector largura = CrossProduct(direction, altura); // produto vetorial (perpendicular)

                // Ajuste caso vetor largura esteja com comprimento 0 (direção vertical)
                if (largura.GetLength() < 0.001)
                {
                    altura = new Vector(0, 1, 0);
                    largura = CrossProduct(direction, altura);
                }

                largura.Normalize();
                altura.Normalize();

                // Multiplica vetores pelos tamanhos reais
                Vector abaVec = new Vector(largura.X * aba, largura.Y * aba, largura.Z * aba);
                Vector almaVec = new Vector(altura.X * alma, altura.Y * alma, altura.Z * alma);

                // Posição inicial
                Point basePoint = ponto1;

                // Construção dos 4 pontos da "C"
                Point p1 = basePoint;
                Point p2 = new Point(p1.X + abaVec.X, p1.Y + abaVec.Y, p1.Z + abaVec.Z);
                Point p3 = new Point(p2.X + almaVec.X, p2.Y + almaVec.Y, p2.Z + almaVec.Z);
                Point p4 = new Point(p3.X - abaVec.X, p3.Y - abaVec.Y, p3.Z - abaVec.Z);

                // Gera deslocamento até a segunda viga
                Vector alongVec = new Vector(direction.X * comprimento, direction.Y * comprimento, direction.Z * comprimento);
                Point p1_end = new Point(p1.X + alongVec.X, p1.Y + alongVec.Y, p1.Z + alongVec.Z);
                Point p2_end = new Point(p2.X + alongVec.X, p2.Y + alongVec.Y, p2.Z + alongVec.Z);
                Point p3_end = new Point(p3.X + alongVec.X, p3.Y + alongVec.Y, p3.Z + alongVec.Z);
                Point p4_end = new Point(p4.X + alongVec.X, p4.Y + alongVec.Y, p4.Z + alongVec.Z);

                // Criação do PolyBeam (com perfil arbitrário)
                PolyBeam polyBeam = new PolyBeam
                {
                    Profile = new Profile { ProfileString = "CHG1.5X992" }, // perfil simbólico (real é definido pela geometria)
                    Material = new Material { MaterialString = "S235JR" },
                    Class = "8",
                    Name = "Tirante CHG",
                    Position = new Position
                    {
                        Plane = Position.PlaneEnum.LEFT,
                        Rotation = Position.RotationEnum.FRONT,
                        Depth = Position.DepthEnum.BEHIND
                    }
                };

                // Adiciona os pontos da "C"
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(p1, null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(p2, null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(p3, null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(p4, null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(p1_end, null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(p2_end, null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(p3_end, null));
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(p4_end, null));

                if (polyBeam.Insert())
                {
                    model.CommitChanges();
                    MessageBox.Show($"Tirante PolyBeam criado com sucesso! Comprimento: {Math.Round(comprimento, 2)} mm");
                    labelinformacao.Text = "Tirante criado com sucesso!";
                }
                else
                {
                    MessageBox.Show("Erro ao criar Tirante.");
                    labelinformacao.Text = "Erro ao criar Tirante.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
                labelinformacao.Text = "Erro: " + ex.Message;
            }
        }

        private Vector CrossProduct(Vector a, Vector b)
        {
            return new Vector(
                a.Y * b.Z - a.Z * b.Y,
                a.Z * b.X - a.X * b.Z,
                a.X * b.Y - a.Y * b.X
            );
        }





    }
}

