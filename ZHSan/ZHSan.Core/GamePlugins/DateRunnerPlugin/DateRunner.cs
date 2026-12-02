using GameFreeText;
using GameGlobal;
using GameManager;
using GameObjects;
using GamePanels;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using WorldOfTheThreeKingdoms.GameScreens;

namespace DateRunnerPlugin
{

    internal class DateRunner : Tool
    {
        internal PlatformTexture BackgroundTexture;
        internal GameDate Date;
        private int daysLeftBackUp;

        public Font DaysLeftTextBuilder = new Font();
        //internal FreeTextBuilder DaysLeftTextBuilder = new FreeTextBuilder();

        internal Color DaysLeftTextColor;
        internal Rectangle DaysLeftTextPosition;
        //private Texture2D DaysLeftTextTexture;
        internal int DaysToGo = 1;
        internal Rectangle DaysToGoFirstDigitTextPosition;
        //private Texture2D DaysToGoFirstDigitTextTexture;
        internal Rectangle DaysToGoSecondDigitTextPosition;
        //private Texture2D DaysToGoSecondDigitTextTexture;

        public Font DaysToGoTextBuilder = new Font();
        //internal FreeTextBuilder DaysToGoTextBuilder = new FreeTextBuilder();

        internal Color DaysToGoTextColor;
        private PlatformTexture FirstDigitLowerArrowDisplayTexture;
        internal Rectangle FirstDigitLowerArrowPosition;
        private PlatformTexture FirstDigitUpperArrowDisplayTexture;
        internal Rectangle FirstDigitUpperArrowPosition;
        internal PlatformTexture LowerArrowSelectedTexture;
        internal PlatformTexture LowerArrowTexture;
        internal PlatformTexture PauseSelectedTexture;
        internal PlatformTexture PauseTexture;
        private PlatformTexture PlayDisplayTexture;
        private bool playing = false;
        internal Rectangle PlayPosition;
        internal PlatformTexture PlaySelectedTexture;
        internal PlatformTexture PlayTexture;
#pragma warning disable CS0414 // The field 'DateRunner.runLastDay' is assigned but its value is never used
        private bool runLastDay = false;
#pragma warning restore CS0414 // The field 'DateRunner.runLastDay' is assigned but its value is never used
        
        private PlatformTexture SecondDigitLowerArrowDisplayTexture;
        internal Rectangle SecondDigitLowerArrowPosition;
        private PlatformTexture SecondDigitUpperArrowDisplayTexture;
        internal Rectangle SecondDigitUpperArrowPosition;
        private PlatformTexture StopDisplayTexture;
        internal Rectangle StopPosition;
        internal PlatformTexture StopSelectedTexture;
        internal PlatformTexture StopTexture;
        internal bool Updated = false;
        internal PlatformTexture UpperArrowSelectedTexture;
        internal PlatformTexture UpperArrowTexture;
        internal bool yizhiyunxing = false;

        private const int MaxTurns = 999;

        ButtonTexture btChangeDays = null;

        public DateRunner()
        {
            btChangeDays = new ButtonTexture(@"Content\Textures\Resources\Start\Setting", "Setting", null);
            btChangeDays.Scale = 0.8f;
            btChangeDays.OnButtonPress += (sender, e) =>
            {
                GameDelegates.VoidFunction function = null;

                Session.MainGame.mainGameScreen.Plugins.NumberInputerPlugin.SetMax(MaxTurns);
                Session.MainGame.mainGameScreen.Plugins.NumberInputerPlugin.SetUnit("回合");
                Session.MainGame.mainGameScreen.Plugins.NumberInputerPlugin.SetMapPosition(ShowPosition.Center);
                Session.MainGame.mainGameScreen.Plugins.NumberInputerPlugin.SetDepthOffset(-0.01f);
                if (function == null)
                {
                    function = delegate
                    {
                        var number = Session.MainGame.mainGameScreen.Plugins.NumberInputerPlugin.Number;
                        if (number < 1)
                        {
                            number = 1;
                        }
                        DaysToGo = number;
                        this.Updated = false;
                    };
                }
                Session.MainGame.mainGameScreen.Plugins.NumberInputerPlugin.SetEnterFunction(function);
                Session.MainGame.mainGameScreen.Plugins.NumberInputerPlugin.IsShowing = true;
            };
        }

        internal void DateGo()
        {
            if (this.playing && (this.DaysLeft > 0))
            {
                this.DateStartRunning();
            }
        }

        private void DateStartRunning()
        {
            if (this.Date.StartRunning())
            {
            }
        }

        internal void DateStop()
        {
            if (this.Date.EndRunning() && !Session.GlobalVariables.EnableResposiveThreading)
            {
                if (this.yizhiyunxing)
                {
                    this.DaysLeft = MaxTurns;
                }
                this.Date.Go();
                if (this.DaysLeft == 0)
                {
                    this.playing = false;
                    if (this.PlayDisplayTexture == this.PauseSelectedTexture)
                    {
                        this.PlayDisplayTexture = this.PlaySelectedTexture;
                    }
                    else
                    {
                        this.PlayDisplayTexture = this.PlayTexture;
                    }
                }
                this.Updated = false;
            }
        }

        private string DaysLeftString()
        {
            int daysLeftBackUp = this.daysLeftBackUp;
            if (daysLeftBackUp == 0)
            {
                daysLeftBackUp = this.DaysLeft;
            }
            return daysLeftBackUp.ToString("D2");
        }

        public override void Draw()
        {
            CacheManager.Draw(this.PlayDisplayTexture, this.PlayDisplayPosition, null, Color.White, 0f, Vector2.Zero, SpriteEffects.None, 0.099f);
            CacheManager.Draw(this.StopDisplayTexture, this.StopDisplayPosition, null, Color.White, 0f, Vector2.Zero, SpriteEffects.None, 0.099f);

            var position = new Vector2(this.DaysLeftTextDisplayPosition.X, this.DaysLeftTextDisplayPosition.Y);
            CacheManager.DrawString(Session.Current.Font, this.DaysLeftString(), position - new Vector2(0, 5), Color.White, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0.0999f);
            CacheManager.DrawString(Session.Current.Font, this.DaysToGo.ToString("D2"), position + new Vector2(0, 13), Color.Yellow, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0.08f);

            btChangeDays.Draw();
        }

        public override void DrawBackground(Rectangle Position)
        {
            CacheManager.Draw(this.BackgroundTexture, Position, null, Color.White, 0f, Vector2.Zero, SpriteEffects.None, 0.09999f);
        }

        internal void Initialize(Screen screen)
        {            
            screen.OnMouseLeftUp += new Screen.MouseLeftUp(this.screen_OnMouseLeftUp);
            screen.OnMouseMove += new Screen.MouseMove(this.screen_OnMouseMove);
        }

        public void Pause()
        {
            if (((this.DaysLeft > 1) && this.playing) && (this.daysLeftBackUp == 0))
            {
                this.yizhiyunxing = false;
                this.daysLeftBackUp = this.DaysLeft - 1;
                this.DaysLeft = 1;
                this.PlayDisplayTexture = this.PlaySelectedTexture;
                this.Updated = false;
            }
        }

        public void Reset()
        {
            this.playing = false;
            this.DaysLeft = 0;
            this.daysLeftBackUp = 0;
            this.PlayDisplayTexture = this.PlayTexture;
            this.Updated = false;
        }

        internal void ResetDisplayTextures()
        {
            this.FirstDigitUpperArrowDisplayTexture = this.UpperArrowTexture;
            this.FirstDigitLowerArrowDisplayTexture = this.LowerArrowTexture;
            this.SecondDigitUpperArrowDisplayTexture = this.UpperArrowTexture;
            this.SecondDigitLowerArrowDisplayTexture = this.LowerArrowTexture;
            this.ResetPlayDisplayTexture();
            this.StopDisplayTexture = this.StopTexture;
        }

        private void ResetPlayDisplayTexture()
        {
            if (this.playing)
            {
                this.PlayDisplayTexture = this.PauseTexture;
            }
            else
            {
                this.PlayDisplayTexture = this.PlayTexture;
            }
        }

        public void Run()
        {
            if ((((this.DaysLeft == 0) && (this.daysLeftBackUp == 0)) && (this.DaysToGo > 0)) && !this.playing)
            {
                if ((Session.Current.Scenario.CurrentFaction == Session.Current.Scenario.CurrentPlayer) && Session.Current.Scenario.CurrentPlayer.Controlling)
                {
                    if (Session.Current.Scenario.CurrentPlayer != null)
                    {
                        Session.Current.Scenario.CurrentPlayer.Passed = true;
                        Session.Current.Scenario.CurrentPlayer.Controlling = false;
                    }
                    if (Session.Current.Scenario.IsLastPlayer(Session.Current.Scenario.CurrentPlayer))
                    {
                        this.RunDays(this.DaysToGo);
                    }
                }
            }
            else if (((this.DaysLeft > 1) && this.playing) && (this.daysLeftBackUp == 0)) //这里是暂停
            {
                this.Pause();
            }
            else if ((((this.daysLeftBackUp > 0) && !this.playing) && (this.DaysLeft == 0)) && ((Session.Current.Scenario.CurrentFaction == Session.Current.Scenario.CurrentPlayer) && Session.Current.Scenario.CurrentPlayer.Controlling))
            {
                if (Session.Current.Scenario.CurrentPlayer != null)
                {
                    Session.Current.Scenario.CurrentPlayer.Passed = true;
                    Session.Current.Scenario.CurrentPlayer.Controlling = false;
                }
                if (Session.Current.Scenario.IsLastPlayer(Session.Current.Scenario.CurrentPlayer))
                {
                    this.RunDays(0);
                }
            }
        }

        internal void RunDays(int Days)
        {
            if (Days == -999)
            {
                this.yizhiyunxing = true;
            }
            this.playing = true;
            this.DaysLeft += Days + this.daysLeftBackUp;
            this.daysLeftBackUp = 0;
            if (this.DaysLeft > MaxTurns || this.yizhiyunxing)
            {
                this.DaysLeft = MaxTurns;
            }
            this.Updated = false;
            if (this.PlayDisplayTexture == this.PlayTexture)
            {
                this.PlayDisplayTexture = this.PauseTexture;
            }
            else if (this.PlayDisplayTexture == this.PlaySelectedTexture)
            {
                this.PlayDisplayTexture = this.PauseSelectedTexture;
            }
        }

        private void screen_OnMouseLeftUp(Point position)
        {
            if (base.Enabled)
            {
                if (StaticMethods.PointInRectangle(position, this.PlayDisplayPosition))
                {
                    this.Run();
                }
                else if (StaticMethods.PointInRectangle(position, this.StopDisplayPosition))
                {
                    this.Stop();
                }
                //else if (StaticMethods.PointInRectangle(position, this.FirstDigitUpperArrowDisplayPosition))
                //{
                //    if (this.DaysToGo <= 0x63)
                //    {
                //        this.DaysToGo += 10;
                //        if (this.DaysToGo > 0x63)
                //        {
                //            this.DaysToGo = 0x63;
                //        }
                //        this.Updated = false;
                //    }
                //}
                //else if (StaticMethods.PointInRectangle(position, this.FirstDigitLowerArrowDisplayPosition))
                //{
                //    if (this.DaysToGo > 1)
                //    {
                //        this.DaysToGo -= 10;
                //        if (this.DaysToGo < 1)
                //        {
                //            this.DaysToGo = 1;
                //        }
                //        this.Updated = false;
                //    }
                //}
                //else if (StaticMethods.PointInRectangle(position, this.SecondDigitUpperArrowDisplayPosition))
                //{
                //    if (this.DaysToGo < 0x63)
                //    {
                //        this.DaysToGo++;
                //        this.Updated = false;
                //    }
                //}
                //else if (StaticMethods.PointInRectangle(position, this.SecondDigitLowerArrowDisplayPosition) && (this.DaysToGo > 1))
                //{
                //    this.DaysToGo--;
                //    this.Updated = false;
                //}
            }
        }

        private void screen_OnMouseMove(Point position, bool leftDown)
        {
            if (base.Enabled)
            {
                if (StaticMethods.PointInRectangle(position, this.PlayDisplayPosition))
                {
                    if (this.PlayDisplayTexture == this.PlayTexture)
                    {
                        this.PlayDisplayTexture = this.PlaySelectedTexture;
                    }
                    else if (this.PlayDisplayTexture == this.PauseTexture)
                    {
                        this.PlayDisplayTexture = this.PauseSelectedTexture;
                    }
                    this.StopDisplayTexture = this.StopTexture;
                }
                else if (StaticMethods.PointInRectangle(position, this.StopDisplayPosition))
                {
                    this.StopDisplayTexture = this.StopSelectedTexture;
                    this.ResetPlayDisplayTexture();
                }
                //else if (StaticMethods.PointInRectangle(position, this.FirstDigitUpperArrowDisplayPosition))
                //{
                //    this.FirstDigitUpperArrowDisplayTexture = this.UpperArrowSelectedTexture;
                //}
                //else if (StaticMethods.PointInRectangle(position, this.FirstDigitLowerArrowDisplayPosition))
                //{
                //    this.FirstDigitLowerArrowDisplayTexture = this.LowerArrowSelectedTexture;
                //}
                //else if (StaticMethods.PointInRectangle(position, this.SecondDigitUpperArrowDisplayPosition))
                //{
                //    this.SecondDigitUpperArrowDisplayTexture = this.UpperArrowSelectedTexture;
                //}
                //else if (StaticMethods.PointInRectangle(position, this.SecondDigitLowerArrowDisplayPosition))
                //{
                //    this.SecondDigitLowerArrowDisplayTexture = this.LowerArrowSelectedTexture;
                //}
                else
                {
                    this.ResetDisplayTextures();
                }
            }
        }

        public void Stop()
        {
            this.yizhiyunxing = false;
            if (this.playing && this.DaysLeft > 0)
            {
                this.daysLeftBackUp = 0;
                this.DaysLeft = 1;
                this.PlayDisplayTexture = this.PlayTexture;
                this.Updated = false;
            }
            else if (((!this.playing && (this.daysLeftBackUp > 0)) && (this.DaysLeft == 0)) && ((Session.Current.Scenario.CurrentFaction == Session.Current.Scenario.CurrentPlayer) && Session.Current.Scenario.CurrentPlayer.Controlling))
            {
                if (Session.Current.Scenario.CurrentPlayer.Passed)
                {
                    Session.Current.Scenario.CurrentPlayer.Passed = false;
                }
                this.daysLeftBackUp = 0;

                this.PlayDisplayTexture = this.PlayTexture;
                this.Updated = false;
            }
        }

        public override void Update()
        {
            if (!this.Updated)
            {
                //int num = this.DaysToGo % 10;
                //this.DaysToGoSecondDigitTextTexture = this.DaysToGoTextBuilder.CreateTextTexture(num.ToString());
                //this.DaysToGoFirstDigitTextTexture = this.DaysToGoTextBuilder.CreateTextTexture(((this.DaysToGo / 10) % 10).ToString());
                //this.DaysLeftTextTexture = this.DaysLeftTextBuilder.CreateTextTexture(this.DaysLeftString());
                this.Updated = true;
            }

            var pos = new Vector2(this.DaysToGoFirstDigitTextDisplayPosition.X - 5, this.DaysToGoFirstDigitTextDisplayPosition.Y - 15);

            btChangeDays.Position = pos;

            btChangeDays.Update();
        }

        internal int DaysLeft
        {
            get
            {
                return this.Date.DaysLeft;
            }
            set
            {
                this.Date.DaysLeft = value;
            }
        }

        private Rectangle DaysLeftTextDisplayPosition
        {
            get
            {
                return new Rectangle(this.DaysLeftTextPosition.X + this.DisplayOffset.X, this.DaysLeftTextPosition.Y + this.DisplayOffset.Y, this.DaysLeftTextPosition.Width, this.DaysLeftTextPosition.Height);
            }
        }

        private Rectangle DaysToGoFirstDigitTextDisplayPosition
        {
            get
            {
                return new Rectangle(this.DaysToGoFirstDigitTextPosition.X + this.DisplayOffset.X, this.DaysToGoFirstDigitTextPosition.Y + this.DisplayOffset.Y, this.DaysToGoFirstDigitTextPosition.Width, this.DaysToGoFirstDigitTextPosition.Height);
            }
        }

        private Rectangle DaysToGoSecondDigitTextDisplayPosition
        {
            get
            {
                return new Rectangle(this.DaysToGoSecondDigitTextPosition.X + this.DisplayOffset.X, this.DaysToGoSecondDigitTextPosition.Y + this.DisplayOffset.Y, this.DaysToGoSecondDigitTextPosition.Width, this.DaysToGoSecondDigitTextPosition.Height);
            }
        }

        private Rectangle FirstDigitLowerArrowDisplayPosition
        {
            get
            {
                return new Rectangle(this.FirstDigitLowerArrowPosition.X + this.DisplayOffset.X, this.FirstDigitLowerArrowPosition.Y + this.DisplayOffset.Y, this.FirstDigitLowerArrowPosition.Width, this.FirstDigitLowerArrowPosition.Height);
            }
        }

        private Rectangle FirstDigitUpperArrowDisplayPosition
        {
            get
            {
                return new Rectangle(this.FirstDigitUpperArrowPosition.X + this.DisplayOffset.X, this.FirstDigitUpperArrowPosition.Y + this.DisplayOffset.Y, this.FirstDigitUpperArrowPosition.Width, this.FirstDigitUpperArrowPosition.Height);
            }
        }

        private Rectangle PlayDisplayPosition
        {
            get
            {
                return new Rectangle(this.PlayPosition.X + this.DisplayOffset.X, this.PlayPosition.Y + this.DisplayOffset.Y, this.PlayPosition.Width, this.PlayPosition.Height);
            }
        }

        private Rectangle SecondDigitLowerArrowDisplayPosition
        {
            get
            {
                return new Rectangle(this.SecondDigitLowerArrowPosition.X + this.DisplayOffset.X, this.SecondDigitLowerArrowPosition.Y + this.DisplayOffset.Y, this.SecondDigitLowerArrowPosition.Width, this.SecondDigitLowerArrowPosition.Height);
            }
        }

        private Rectangle SecondDigitUpperArrowDisplayPosition
        {
            get
            {
                return new Rectangle(this.SecondDigitUpperArrowPosition.X + this.DisplayOffset.X, this.SecondDigitUpperArrowPosition.Y + this.DisplayOffset.Y, this.SecondDigitUpperArrowPosition.Width, this.SecondDigitUpperArrowPosition.Height);
            }
        }

        private Rectangle StopDisplayPosition
        {
            get
            {
                return new Rectangle(this.StopPosition.X + this.DisplayOffset.X, this.StopPosition.Y + this.DisplayOffset.Y, this.StopPosition.Width, this.StopPosition.Height);
            }
        }
    }
}

