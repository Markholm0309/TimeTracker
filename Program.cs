using TimeTracker.Services;
using TimeTracker.Storage;
using TimeTracker.UI;

var store = new TaskStore();
var timer = new TimerService(store);
var menu = new Menu(store, timer);

menu.Run();