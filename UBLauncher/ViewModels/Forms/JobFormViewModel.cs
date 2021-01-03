using Caliburn.Micro;
using GongSolutions.Wpf.DragDrop;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using UBLauncher.Events;
using UBLauncher.Models;
using UBLauncher.Models.LoginActions;
using UBLauncher.Models.LoginRules;
using UBLauncher.ViewModels.Rules;

namespace UBLauncher.ViewModels.Forms {
    class JobFormViewModel : Screen, IDropTarget, IHandle<UpdateCommandActionEvent> {
        private IEventAggregator eventAggregator;
        private IWindowManager windowManager;
        private SimpleContainer container;
        private readonly ChooseRuleTypeViewModel ruleTypeMenu;
        
        public string WindowTitle { get; set; }

        private Job _job = new Job();
        public Job Job {
            get { return _job; }
            set {
                _job = value;
                Name = _job.Name;
                Actions = new BindableCollection<JobAction>(_job.Actions);
                RootCondition = _job.RootCondition;
                NotifyOfPropertyChange(() => Job);
            }
        }


        public MultipleCondition RootCondition { get; set; } = new MultipleCondition(null) {
            ConditionType = MultipleConditionType.All,
            ExpectedResult = true
        };

        public BindableCollection<JobAction> Actions { get; private set; } = new BindableCollection<JobAction>();

        public IReadOnlyList<MultipleConditionType> MultipleConditionTypes { get; } = Enum.GetValues(typeof(MultipleConditionType)).Cast<MultipleConditionType>().ToList();

        private string _name = "New Job";
        public string Name {
            get { return _name; }
            set { _name = value; NotifyOfPropertyChange(() => Name); }
        }

        void IDropTarget.DragOver(IDropInfo dropInfo) {
            dropInfo.DropTargetAdorner = DropTargetAdorners.Insert;
            dropInfo.Effects = DragDropEffects.All;
        }

        void IDropTarget.Drop(IDropInfo dropInfo) {
            JobAction sourceItem = null;

            if (dropInfo.Data is JobAction)
                sourceItem = dropInfo.Data as JobAction;

            if (sourceItem == null)
                return;

            var currentPos = Actions.IndexOf(sourceItem);
            Actions.Remove(sourceItem);
            Actions.Insert(currentPos < dropInfo.InsertIndex ? dropInfo.InsertIndex - 1 : dropInfo.InsertIndex, sourceItem);
        }

        public JobFormViewModel(IWindowManager windowManager, SimpleContainer container, IEventAggregator eventAggregator) {
            this.eventAggregator = eventAggregator;
            this.windowManager = windowManager;
            this.container = container;
        }

        protected override void OnActivate() {
            eventAggregator.Subscribe(this);
            base.OnActivate();
        }

        protected override void OnDeactivate(bool close) {
            eventAggregator.Unsubscribe(this);
            base.OnDeactivate(close);
        }

        public void AddAction() {
            var viewModel = container.GetInstance<CommandActionViewModel>();
            viewModel.CommandAction = new CommandAction();
            windowManager.ShowDialog(viewModel);
        }

        public void EditLoginAction(CommandAction data) {
            var viewModel = container.GetInstance<CommandActionViewModel>();
            viewModel.CommandAction = data;
            windowManager.ShowDialog(viewModel);
        }

        public void RemoveLoginAction(CommandAction data) {
            var title = "Delete Confirmation";
            var text = $"Are you sure you want to delete the {data.GetType().ToString().Split('.').Last()}?";
            MessageBoxResult messageBoxResult = MessageBox.Show(text, title, MessageBoxButton.YesNo);
            if (messageBoxResult == MessageBoxResult.Yes) {
                Actions.Remove(data);
            }
        }

        public void Handle(UpdateCommandActionEvent message) {
            if (!Actions.Contains(message.CommandAction))
                Actions.Add(message.CommandAction);
        }

        public void Save() {
            Job.Name = Name;
            Job.RootCondition = RootCondition;

            Job.Actions.Clear();
            foreach (var action in Actions)
                Job.Actions.Add(action);


            eventAggregator.PublishOnUIThread(new SaveJobEvent() {
                Job = Job
            });

            TryClose();
        }
    }
}
