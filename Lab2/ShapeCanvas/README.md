# Shape Canvas — WPF Design Patterns Demo

Проект демонстрирует 5 структурных GoF-паттернов на примере редактора фигур.

## Структура проекта

```
ShapeCanvas/
├── ShapeCanvas.csproj
├── App.xaml / App.xaml.cs
├── Patterns/
│   ├── Composite/
│   │   ├── IShape.cs              ← Component (интерфейс)
│   │   ├── CircleShape.cs         ← Leaf
│   │   ├── RectangleShape.cs      ← Leaf
│   │   └── ShapeGroup.cs          ← Composite
│   ├── Decorator/
│   │   ├── ShapeDecorator.cs      ← Abstract Decorator
│   │   ├── ShadowDecorator.cs     ← Concrete Decorator
│   │   ├── BorderDecorator.cs     ← Concrete Decorator
│   │   └── OpacityDecorator.cs    ← Concrete Decorator
│   ├── Adapter/
│   │   ├── IExporter.cs           ← Target
│   │   ├── SvgLibrary.cs          ← Adaptee #1
│   │   ├── JsonLibrary.cs         ← Adaptee #2
│   │   ├── SvgExporterAdapter.cs  ← Adapter #1
│   │   └── JsonExporterAdapter.cs ← Adapter #2
│   ├── Proxy/
│   │   ├── IImageShape.cs         ← Subject
│   │   ├── RealImageShape.cs      ← RealSubject
│   │   └── ImageProxy.cs          ← Proxy
│   └── Facade/
│       └── DrawingFacade.cs       ← Facade
├── ViewModels/
│   └── MainViewModel.cs
└── Views/
    ├── MainWindow.xaml
    └── MainWindow.xaml.cs
```

## Запуск

1. Открыть `ShapeCanvas.csproj` в Visual Studio 2022 или Rider
2. Restore NuGet: `CommunityToolkit.Mvvm`, `Newtonsoft.Json`
3. Запустить (F5)

## Паттерны — краткое объяснение

### 1. Composite
- **IShape** — Component: единый интерфейс для листьев и групп
- **CircleShape, RectangleShape** — Leaf: конечные узлы
- **ShapeGroup** — Composite: содержит List<IShape>, Draw() рекурсивен

### 2. Decorator
- **ShapeDecorator** — абстрактный декоратор, делегирует _wrappee
- **ShadowDecorator / BorderDecorator / OpacityDecorator** — добавляют эффекты
- Цепочка: `new ShadowDecorator(new BorderDecorator(new Circle()))`

### 3. Adapter
- **IExporter** — Target, которого ожидает приложение
- **SvgLibrary / JsonLibrary** — Adaptee с несовместимыми методами
- **SvgExporterAdapter / JsonExporterAdapter** — реализуют IExporter, внутри вызывают Adaptee

### 4. Proxy (Virtual Proxy)
- **IImageShape** — Subject
- **RealImageShape** — тяжёлый объект, грузит изображение в конструкторе
- **ImageProxy** — откладывает создание RealImageShape до первого Display()

### 5. Facade
- **DrawingFacade** — скрывает Composite, Decorator и Adapter за простыми методами
- ViewModel вызывает `facade.AddCircle()`, `facade.ApplyShadow()`, `facade.ExportAs()`
