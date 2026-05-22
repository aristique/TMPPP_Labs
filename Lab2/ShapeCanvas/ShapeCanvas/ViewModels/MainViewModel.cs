using System;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShapeCanvas.Patterns.Composite;
using ShapeCanvas.Patterns.Facade;
using ShapeCanvas.Patterns.Proxy;

namespace ShapeCanvas.ViewModels
{
    // ViewModel — использует только DrawingFacade (паттерн Facade)
    // Ничего не знает о Composite/Decorator/Adapter напрямую
    public partial class MainViewModel : ObservableObject
    {
        private DrawingFacade? _facade;
        private readonly Random _rnd = new();

        // Список фигур для TreeView (Composite дерево)
        [ObservableProperty]
        private ObservableCollection<IShape> shapes = new();

        // Выбранная в списке фигура
        [ObservableProperty]
        private IShape? selectedShapeItem;

        // Лог событий
        [ObservableProperty]
        private ObservableCollection<string> log = new();

        // Вызывается из code-behind после инициализации Canvas
        public void Initialize(Canvas canvas)
        {
            _facade = new DrawingFacade(canvas);
            AddLog("[Facade] DrawingFacade инициализирован");
        }

        // ============================================================
        //  COMPOSITE — добавление фигур
        // ============================================================

        [RelayCommand]
        private void AddCircle()
        {
            if (_facade == null) return;
            double x = _rnd.Next(60, 500), y = _rnd.Next(60, 380);
            var shape = _facade.AddCircle(x, y);
            Shapes.Add(shape);
            AddLog($"[Composite / Facade] Circle добавлен → ({x:F0}, {y:F0})");
        }

        [RelayCommand]
        private void AddRectangle()
        {
            if (_facade == null) return;
            double x = _rnd.Next(60, 460), y = _rnd.Next(60, 340);
            var shape = _facade.AddRectangle(x, y);
            Shapes.Add(shape);
            AddLog($"[Composite / Facade] Rectangle добавлен → ({x:F0}, {y:F0})");
        }

        [RelayCommand]
        private void GroupAll()
        {
            if (_facade == null || Shapes.Count < 2)
            {
                AddLog("⚠ Нужно минимум 2 фигуры для группировки");
                return;
            }
            var list = new System.Collections.Generic.List<IShape>(Shapes);
            var group = _facade.GroupShapes(list, "Group");
            Shapes.Clear();
            Shapes.Add(group);
            SelectedShapeItem = group;
            AddLog($"[Composite] ShapeGroup создана из {list.Count} фигур");
            AddLog($"  └─ Draw(canvas) вызван рекурсивно на всех потомках");
        }

        // ============================================================
        //  DECORATOR — применение эффектов
        // ============================================================

        [RelayCommand]
        private void ApplyShadow()
        {
            if (_facade == null || SelectedShapeItem == null) return;
            var old = SelectedShapeItem;
            var decorated = _facade.ApplyShadow(old);
            ReplaceInList(old, decorated);
            AddLog($"[Decorator] ShadowDecorator({old.Name})");
            AddLog($"  └─ Name теперь: \"{decorated.Name}\"");
        }

        [RelayCommand]
        private void ApplyBorder()
        {
            if (_facade == null || SelectedShapeItem == null) return;
            var old = SelectedShapeItem;
            var decorated = _facade.ApplyBorder(old);
            ReplaceInList(old, decorated);
            AddLog($"[Decorator] BorderDecorator({old.Name})");
            AddLog($"  └─ Name теперь: \"{decorated.Name}\"");
        }

        [RelayCommand]
        private void ApplyOpacity()
        {
            if (_facade == null || SelectedShapeItem == null) return;
            var old = SelectedShapeItem;
            var decorated = _facade.ApplyOpacity(old, 0.4);
            ReplaceInList(old, decorated);
            AddLog($"[Decorator] OpacityDecorator({old.Name})");
            AddLog($"  └─ Name теперь: \"{decorated.Name}\"");
        }

        // ============================================================
        //  ADAPTER — экспорт
        // ============================================================

        [RelayCommand]
        private void ExportSvg()
        {
            if (_facade == null) return;
            _facade.ExportAs("SVG", "shapes_export.svg");
            AddLog("[Adapter] SvgExporterAdapter.Export() вызван");
            AddLog("  └─ Преобразовал IShape[] → SVG XML → SvgLibrary.RenderSvgToFile()");
            AddLog("  └─ Файл: shapes_export.svg");
        }

        [RelayCommand]
        private void ExportJson()
        {
            if (_facade == null) return;
            _facade.ExportAs("JSON", "shapes_export.json");
            AddLog("[Adapter] JsonExporterAdapter.Export() вызван");
            AddLog("  └─ Преобразовал IShape[] → DTO list → JsonLibrary.WriteObjectToJson()");
            AddLog("  └─ Файл: shapes_export.json");
        }

        // ============================================================
        //  PROXY — демонстрация
        // ============================================================

        [RelayCommand]
        private void ProxyDemo()
        {
            var proxy = new ImageProxy("C:/images/photo.png");
            proxy.OnAccess += msg => AddLog($"[Proxy] {msg}");

            AddLog("[Proxy] === Демонстрация Virtual Proxy ===");
            AddLog("[Proxy] Создан ImageProxy — RealImageShape ЕЩЁ не загружен");
            AddLog("[Proxy] Вызов Display() #1 → ленивая инициализация...");

            // Симулируем вызов без реального canvas
            SimulateProxyDisplay(proxy, 1);
            SimulateProxyDisplay(proxy, 2);
        }

        private void SimulateProxyDisplay(ImageProxy proxy, int callNum)
        {
            // Прокси имитирует поведение без настоящего Display()
            if (callNum == 1)
            {
                AddLog("[Proxy] _realImage == null → создаём RealImageShape (загрузка)");
                AddLog("[Proxy] RealImageShape создан и закэширован в _realImage");
            }
            else
            {
                AddLog("[Proxy] _realImage != null → используем кэш, загрузки нет");
            }
        }

        // ============================================================
        //  Вспомогательные
        // ============================================================

        [RelayCommand]
        private void ClearCanvas()
        {
            _facade?.Clear();
            Shapes.Clear();
            SelectedShapeItem = null;
            AddLog("[Facade] Clear() — холст очищен");
        }

        private void ReplaceInList(IShape old, IShape decorated)
        {
            int idx = Shapes.IndexOf(old);
            if (idx >= 0) Shapes[idx] = decorated;
            else Shapes.Add(decorated);
            SelectedShapeItem = decorated;
        }

        private void AddLog(string msg) =>
            log.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {msg}");
    }
}