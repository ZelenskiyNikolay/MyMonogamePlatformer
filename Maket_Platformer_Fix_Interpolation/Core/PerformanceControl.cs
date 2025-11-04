/////////////////////////////////////////////////////////////////////////
//Класс используется только вместе с InputManager
/////////////////////////////////////////////////////////////////////////
// Подключение библиотеки:
// Создать экземпляр класса:
//  private PerformanceControl.PerformanceControl _performanceControl;
//////////////////////////////////////////////////////////////////////////////////////////////
// Иниичиализиговать экземпляр лучше в LoadContent():
// _performanceControl = new PerformanceControl.PerformanceControl(this,_graphics,Fps.Font);
//////////////////////////////////////////////////////////////////////////////////////////////
// Запустить метод апдейт в апдейт
// _performanceControl.Update(gameTime);
//////////////////////////////////////////////////////////////////////////////////////////////
// Запустиить метод отрисовки перед завершением кадра:
//  _performanceControl.Draw(_spriteBatch);
// _spriteBatch.End();
//////////////////////////////////////////////////////////////////////////////////////////////
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;


namespace PerformanceControl
{
    /// <summary>
    /// Набор стандартных разрешений экрана.
    /// </summary>
    public class ScreenDept
    {
        /// <summary>Разрешение 480x320 (HVGA)</summary>
        public readonly Point Hvga = new Point(480,320);
        /// <summary>Разрешение 800x600 (SVGA)</summary>
        public readonly Point Svga = new Point(800, 600);
        /// <summary>Разрешение 1024x768 (Xga)</summary>
        public readonly Point Xga = new Point(1024, 768);
        /// <summary>Разрешение 1280x720 (Hd)</summary>
        public readonly Point Hd = new Point(1280, 720);
        /// <summary>Разрешение 1920x1080 (Fhd)</summary>
        public readonly Point Fhd = new Point(1920, 1080);
        /// <summary>ScreenDeptNov разрешение экрана сейчас
        ///DefoltScreenDept дефолтное разрешение экрана </summary>
        public Point ScreenDeptNov,DefoltScreenDept;
    }
    /// <summary>Перечисление разрешений экрана</summary>
    public enum SelectScreenDept
    {
        Defolt,
        Hvga,
        Svga,
        Xga,
        Hd,
        Fhd
    }

    /// <summary>
    /// Управляет производительностью игры: FPS, VSync, полноэкранным режимом и разрешением.
    /// Используется совместно с <see cref="InputManager"/>.
    /// </summary>
    /// <remarks>
    /// Горячие клавиши:
    /// <list type="bullet">
    ///   <item><description>F1 — показать/скрыть подсказки</description></item>
    ///   <item><description>F2/F3 — уменьшить/увеличить FPS</description></item>
    ///   <item><description>F5 — переключить fullscreen</description></item>
    ///   <item><description>F6 — переключить VSync</description></item>
    ///   <item><description>F8 — открыть меню выбора разрешений</description></item>
    /// </list>
    /// </remarks>
    public class PerformanceControl
    {
        public static readonly Point Xga = new Point(1024, 768);
        private Game _game;
        private GraphicsDeviceManager _graphics;
        private SpriteFont _font;
        private bool _showHint = false;
        private int _fps,_defoltFps;
        private int _fpsMin = 30;
        private int _fpsMax = 3000;
        private bool _isFullScreen,_defoltFullScreen;
        private bool _isVsinc, _defoltVsinc;
        private ScreenDept _screenDept;
        private SelectScreenDept _select,_previousSelect;
        private bool _menuActive = false;
        private Texture2D _pixel;
        private Rectangle _menuRect = new Rectangle(0,95,500,220);
        private bool _HideInterface = false;
        /// Создаёт экземпляр класса <see cref="PerformanceControl"/>.
        /// </summary>
        /// <param name="game">Ссылка на основной объект <see cref="Game"/>.</param>
        /// <param name="graphics">Менеджер графики <see cref="GraphicsDeviceManager"/>.</param>
        /// <param name="font">Шрифт для вывода информации на экран.</param>
        /// <param name="defoltFps">Базовое значение FPS при запуске.</param>
        /// <param name="defoltVsinc">Включён ли VSync по умолчанию.</param>
        /// <param name="defoltFullScreen">Запуск в полноэкранном режиме.</param>
        /// <param name="select">Начальное разрешение экрана.</param>
        public PerformanceControl(Game game, GraphicsDeviceManager graphics, SpriteFont font,
            int defoltFps=60,bool defoltVsinc = false,bool defoltFullScreen = false,
            SelectScreenDept select = SelectScreenDept.Xga)
        {
            _game = game;
            _graphics = graphics;
            _font = font;
            _fps = _defoltFps = 60;
            _defoltFullScreen = _isFullScreen = defoltFullScreen;
            _defoltVsinc = _isVsinc = defoltVsinc;
            _select = select;
            _screenDept = new();
            SetDept();
            _screenDept.DefoltScreenDept = _screenDept.ScreenDeptNov;
            ApplyFps();
            _previousSelect = _select;
            if (_pixel == null)
            {
                _pixel = new Texture2D(_game.GraphicsDevice, 1, 1);
                _pixel.SetData(new[] { Color.White });
            }
        }
        /// <summary>Устанавливает значения по умолчанию</summary>
        private void SetDefoltValues()
        {
            _screenDept.ScreenDeptNov = _screenDept.DefoltScreenDept;
            _isFullScreen = _defoltFullScreen;
            _graphics.IsFullScreen = _defoltFullScreen;
            _isVsinc = _defoltVsinc;
            _graphics.SynchronizeWithVerticalRetrace = _defoltVsinc;
            _fps = _defoltFps;
            _graphics.PreferredBackBufferWidth = _screenDept.ScreenDeptNov.X;
            _graphics.PreferredBackBufferHeight = _screenDept.ScreenDeptNov.Y;
            _game.TargetElapsedTime = TimeSpan.FromSeconds(1.0 / _fps);
            _graphics.ApplyChanges();
        }
        private void SetDept()
        {
            switch (_select) 
            { 
                case SelectScreenDept.Defolt: _screenDept.ScreenDeptNov = _screenDept.Xga; break;
                case SelectScreenDept.Hvga: _screenDept.ScreenDeptNov = _screenDept.Hvga; break;
                case SelectScreenDept.Svga: _screenDept.ScreenDeptNov = _screenDept.Svga; break;
                case SelectScreenDept.Xga: _screenDept.ScreenDeptNov = _screenDept.Xga; break;
                case SelectScreenDept.Hd: _screenDept.ScreenDeptNov = _screenDept.Hd; break;
                case SelectScreenDept.Fhd: _screenDept.ScreenDeptNov = _screenDept.Fhd; break;
            }
        }
        /// <summary>
        /// Обновляет состояние контроллера (обработка нажатий и применение настроек).
        /// </summary>
        public void Update(GameTime gameTime)
        {
            InputManager.Instance.Update();
            var input = InputManager.Instance;

            if (input.IsKeyPressed(Keys.F1))
                _showHint = !_showHint;

            if (input.IsKeyPressed(Keys.F3))
            {
                _fps += 30;
                if (_fps > _fpsMax) _fps = _fpsMax;
                ApplyFps();
            }
            if (input.IsKeyPressed(Keys.F2))
            {
                _fps -= 30;
                if (_fps < _fpsMin) _fps = _fpsMin;
                ApplyFps();
            }

            if (input.IsKeyPressed(Keys.F5))
            {
                _isFullScreen = !_isFullScreen;
                _graphics.IsFullScreen = _isFullScreen;
                _graphics.ApplyChanges();
            }
            if (input.IsKeyPressed(Keys.F6))
            {
                _isVsinc = !_isVsinc;
                _graphics.SynchronizeWithVerticalRetrace = _isVsinc;
                _graphics.ApplyChanges();
            }
            if (input.IsKeyPressed(Keys.F8))
                _menuActive = !_menuActive;

            if (input.IsKeyPressed(Keys.F9))
                SetDefoltValues();

            if (input.IsKeyPressed(Keys.F12))
                _HideInterface = !_HideInterface;

            if (_menuActive)
            {
                if (input.IsKeyPressed(Keys.Up))
                {
                    _select--;
                    if (_select == SelectScreenDept.Defolt) _select = SelectScreenDept.Hvga;
                }
                if (input.IsKeyPressed(Keys.Down))
                {
                    if (_select == SelectScreenDept.Fhd) return;
                    else
                    {
                        _select++;
                    }
                    }
                if (input.IsKeyPressed(Keys.Enter))
                {
                    SetDept();
                    if (!_isFullScreen)
                    {
                        ApplyFps();
                        _previousSelect = _select;
                    }
                    if (_isFullScreen)
                    {
                        if (!ChecDept())
                        {
                            _select = _previousSelect;
                            SetDept();
                        }
                        else
                        {
                            ApplyFps();
                            _previousSelect =_select;
                        }
                    }
                            
                }    
            }
        }
        private bool ChecDept()
        {
            bool supported = false;
            var adapter = _graphics.GraphicsDevice.Adapter;

            foreach (var mode in adapter.SupportedDisplayModes)
            {
                if (mode.Width == _screenDept.ScreenDeptNov.X && mode.Height == _screenDept.ScreenDeptNov.Y)
                {
                    supported = true;
                    return true;
                }
            }
            if (!supported)
            {
                System.Diagnostics.Debug.WriteLine($"⚠️ Монитор не поддерживает {_screenDept.ScreenDeptNov.X}x{_screenDept.ScreenDeptNov.Y}!");
                return false;
            }
            return true;
        }
        private void ApplyFps()
        {
            _graphics.PreferredBackBufferWidth = _screenDept.ScreenDeptNov.X;
            _graphics.PreferredBackBufferHeight = _screenDept.ScreenDeptNov.Y;
            _game.TargetElapsedTime = TimeSpan.FromSeconds(1.0 / _fps);
            _graphics.ApplyChanges();
        }
        /// <summary>
        /// Отрисовывает информацию на экране (FPS, подсказки, меню разрешений).
        /// </summary>
        public void Draw(SpriteBatch spriteBatch)
        {
            if (!_HideInterface)
            {
                if (_showHint && !_menuActive)
                {
                    spriteBatch.DrawString(_font, $"Selected FPS: {_fps}\n[F2/F3] Change FPS\n[F5] Toggle Fullscreen\n[F9] Вернуть настройки Defolt \n[F1] Hide Help",
                                           new Vector2(5, 5), Color.Red);
                }
                else
                {
                    if (_screenDept.ScreenDeptNov.X > 1000)
                    {
                        spriteBatch.DrawString(_font, $"[F1]Help,Selected FPS:{_fps},Vsinc:{_isVsinc},Dept_Now:{_screenDept.ScreenDeptNov}",
                                                new Vector2(130, 0), Color.Red);
                    }
                    else
                    {
                        spriteBatch.DrawString(_font, $"[F1]Help,Selected FPS:{_fps},Vsinc:{_isVsinc},\nDept_Now:{_screenDept.ScreenDeptNov}",
                                                new Vector2(130, 0), Color.Red);
                    }
                }
            }
            if (_menuActive)
            {
                spriteBatch.Draw(_pixel, _menuRect, Color.Black);
                switch (_select)
                {
                    case SelectScreenDept.Hvga:
                        spriteBatch.DrawString(_font, $" МЕНЮ РАЗРЕШЕНИЕ ЭКРАНА:\n--> Hvga(480X320) " +
                                                                              $"\n    Svga(800X600) " +
                                                                              $"\n    Xga(1024X768)" +
                                                                              $"\n    Hd(1280X720)" +
                                                                              $"\n    Fhd(1920X1080)",
                                            new Vector2(5, 100), Color.Red); break;
                    case SelectScreenDept.Svga:
                        spriteBatch.DrawString(_font, $" МЕНЮ РАЗРЕШЕНИЕ ЭКРАНА:\n    Hvga(480X320) " +
                                                                              $"\n--> Svga(800X600) " +
                                                                              $"\n    Xga(1024X768)" +
                                                                              $"\n    Hd(1280X720)" +
                                                                              $"\n    Fhd(1920X1080)",
                                            new Vector2(5, 100), Color.Red); break;
                    case SelectScreenDept.Xga:
                        spriteBatch.DrawString(_font, $" МЕНЮ РАЗРЕШЕНИЕ ЭКРАНА:\n    Hvga(480X320) " +
                                                                              $"\n    Svga(800X600) " +
                                                                              $"\n--> Xga(1024X768)" +
                                                                              $"\n    Hd(1280X720)" +
                                                                              $"\n    Fhd(1920X1080)",
                                            new Vector2(5, 100), Color.Red); break;
                    case SelectScreenDept.Hd:
                        spriteBatch.DrawString(_font, $" МЕНЮ РАЗРЕШЕНИЕ ЭКРАНА:\n    Hvga(480X320) " +
                                                                              $"\n    Svga(800X600) " +
                                                                              $"\n    Xga(1024X768)" +
                                                                              $"\n--> Hd(1280X720)" +
                                                                              $"\n    Fhd(1920X1080)",
                                            new Vector2(5, 100), Color.Red); break;
                    case SelectScreenDept.Fhd:
                        spriteBatch.DrawString(_font, $" МЕНЮ РАЗРЕШЕНИЕ ЭКРАНА:\n    Hvga(480X320) " +
                                                                              $"\n    Svga(800X600) " +
                                                                              $"\n    Xga(1024X768)" +
                                                                              $"\n    Hd(1280X720)" +
                                                                              $"\n--> Fhd(1920X1080)",
                                            new Vector2(5, 100), Color.Red); break;
                }
            }
        }
    }
}

