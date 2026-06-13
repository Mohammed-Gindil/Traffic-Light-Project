using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Traffic_Light_Project
{
    public partial class ctrlTraficeLigth : UserControl
    {
        public ctrlTraficeLigth()
        {
            InitializeComponent();
        }

        public enum enLigth
        {
            Red = 0,
            Yellow = 1,
            Green = 2
        }

        private enLigth _CurrentLight = enLigth.Red;


        public enLigth CurrentLight
        {
            get { return _CurrentLight; }
            set
            {
                _CurrentLight = value;

                switch (_CurrentLight)
                {
                    case enLigth.Red:
                        {
                            pictureBox1.Image = Properties.Resources.Red;
                            lblCountDown.ForeColor = Color.Red;
                            break;
                        }
                    case enLigth.Yellow:
                        {
                            pictureBox1.Image = Properties.Resources.Orange;
                            lblCountDown.ForeColor = Color.Yellow;
                            break;
                        }
                    case enLigth.Green:
                        {
                            pictureBox1.Image = Properties.Resources.Green;
                            lblCountDown.ForeColor = Color.Green;
                            break;
                        }
                    default:
                        pictureBox1.Image = Properties.Resources.Red;
                        lblCountDown.ForeColor = Color.Red;
                        break;
                }
            }
        }

        private int _ReadTime = 10;
        private int _YellowTime = 6;
        private int _GreenTime = 3;

        public int ReadTime
        {
            get { return _ReadTime; }
            set { _ReadTime = value; }
        }

        public int YellowTime
        {
            get { return _YellowTime; }
            set { _YellowTime = value; }
        }

        public int GreenTime
        {
            get { return _GreenTime; }
            set { _GreenTime = value; }
        }


        private int _CountDownLight;

        private int GetCurrentCountDown()
        {
            switch (CurrentLight)
            {
                case enLigth.Red:
                    return ReadTime;
                case enLigth.Yellow:
                    return YellowTime;
                case enLigth.Green:
                    return GreenTime;
                default:
                    return ReadTime;
            }
        }

        public void Start()
        {
            _CountDownLight = GetCurrentCountDown();//get current light
            LightTimeer.Start();
        }

        public void Stop()
        {
            LightTimeer.Stop();
        }
        private void LightTimeer_Tick(object sender, EventArgs e)
        {
            lblCountDown.Text = _CountDownLight.ToString();

            if (_CountDownLight == 0)
            {
                //change Ligth
                _ChangeLigth();
            }
            else
            {
                --_CountDownLight;
            }
        }

        private enLigth _LigthafterChangeOrangeOrGreenOrRed;


        private void _ChangeLigth()
        {

            switch (_CurrentLight)
            {
                case enLigth.Red:
                    {
                        _LigthafterChangeOrangeOrGreenOrRed = enLigth.Green;
                        CurrentLight = enLigth.Yellow;
                        _CountDownLight = YellowTime;
                        lblCountDown.Text = _CountDownLight.ToString();

                        RaiseYellowLightOn();
                        break;
                    }
                case enLigth.Yellow:
                    {
                        if (_LigthafterChangeOrangeOrGreenOrRed == enLigth.Green)
                        {

                            CurrentLight = enLigth.Green;
                            _CountDownLight = GreenTime;
                            lblCountDown.Text = _CountDownLight.ToString();

                            RaiseGreenLightOn();
                            break;
                        }
                        else
                        {

                            CurrentLight = enLigth.Red;
                            _CountDownLight = ReadTime;
                            lblCountDown.Text = _CountDownLight.ToString();


                            RaiseRedLightOn();
                            break;
                        }
                    }

                case enLigth.Green:
                    {
                        _LigthafterChangeOrangeOrGreenOrRed = enLigth.Red;
                        CurrentLight = enLigth.Yellow;
                        _CountDownLight = YellowTime;
                        lblCountDown.Text = _CountDownLight.ToString();

                        RaiseYellowLightOn();
                        break;
                    }
                default:
                    pictureBox1.Image = Properties.Resources.Red;
                    break;
            }
        }


        public class TrafficLigthEventArgs : EventArgs
        {
            public enLigth CurrentLigth { get; set; }

            public TrafficLigthEventArgs(enLigth currentLigth)
            {
                CurrentLigth = currentLigth;
            }
        }

        public event EventHandler<TrafficLigthEventArgs> OnRedlighton;
        public event EventHandler<TrafficLigthEventArgs> OnyellowLightOn;
        public event EventHandler<TrafficLigthEventArgs> OnGreenlighton;

        public void RaiseRedLightOn()
        {
            OnRedlighton?.Invoke(this, new TrafficLigthEventArgs(enLigth.Red));
        }

        public void RaiseYellowLightOn()
        {
            OnyellowLightOn?.Invoke(this, new TrafficLigthEventArgs(enLigth.Yellow));

        }

        public void RaiseGreenLightOn()
        {
            OnGreenlighton?.Invoke(this, new TrafficLigthEventArgs(enLigth.Green));
        }
    }
}
