using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;
using StudentApp.Infrastructure;
using StudentApp.Models;

namespace StudentApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string? _searchText;
        private string? _selectedMajorFilter;
        private Student? _selectedStudent;
        private string _statusMessage = "Ready";
        private string _lastLifecycleEvent = "Not started";
        private string? _loginEmail;
        private string? _loginPassword;
        private string _loginStatus = "Please sign in";
        private bool _isAuthenticated;
        private string? _newName;
        private string? _newEmail;
        private string? _newMajor;
        private string? _newGradeLevel;
        private DateTime? _newDateOfBirth;
        private DateTime? _newEnrollmentDate;
        private int _selectedTabIndex;

        public ObservableCollection<Student> Students { get; }
        public ObservableCollection<string> Majors { get; }
        public ObservableCollection<string> GradeLevels { get; }
        public ICollectionView StudentsView { get; }

        public ICommand AddStudentCommand { get; }
        public ICommand RemoveStudentCommand { get; }
        public ICommand ClearFormCommand { get; }
        public ICommand ResetFilterCommand { get; }
        public ICommand LoginCommand { get; }
        public ICommand LogoutCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainViewModel()
        {
            Majors = new ObservableCollection<string>
            {
                "Computer Science",
                "Mathematics",
                "Business Administration",
                "Physics",
                "History",
                "Engineering"
            };

            GradeLevels = new ObservableCollection<string>
            {
                "Freshman",
                "Sophomore",
                "Junior",
                "Senior"
            };

            Students = new ObservableCollection<Student>(CreateSeedData());
            Students.CollectionChanged += OnStudentsCollectionChanged;

            StudentsView = CollectionViewSource.GetDefaultView(Students);
            StudentsView.Filter = FilterStudent;

            _newMajor = Majors.FirstOrDefault();
            _newGradeLevel = GradeLevels.FirstOrDefault();
            _newDateOfBirth = DateTime.Today.AddYears(-18);
            _newEnrollmentDate = DateTime.Today;
            _selectedTabIndex = 0;

            LoginCommand = new RelayCommand(_ => Login(), _ => CanLogin());
            LogoutCommand = new RelayCommand(_ => Logout(), _ => IsAuthenticated);
            AddStudentCommand = new RelayCommand(_ => AddStudent(), _ => CanAddStudent());
            RemoveStudentCommand = new RelayCommand(_ => RemoveStudent(), _ => SelectedStudent != null);
            ClearFormCommand = new RelayCommand(_ => ClearForm());
            ResetFilterCommand = new RelayCommand(_ => ResetFilter());
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                if (_statusMessage == value)
                {
                    return;
                }

                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }

        public string LastLifecycleEvent
        {
            get => _lastLifecycleEvent;
            set
            {
                if (_lastLifecycleEvent == value)
                {
                    return;
                }

                _lastLifecycleEvent = value;
                OnPropertyChanged(nameof(LastLifecycleEvent));
            }
        }

        public string? LoginEmail
        {
            get => _loginEmail;
            set
            {
                if (_loginEmail == value)
                {
                    return;
                }

                _loginEmail = value;
                OnPropertyChanged(nameof(LoginEmail));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string? LoginPassword
        {
            get => _loginPassword;
            set
            {
                if (_loginPassword == value)
                {
                    return;
                }

                _loginPassword = value;
                OnPropertyChanged(nameof(LoginPassword));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string LoginStatus
        {
            get => _loginStatus;
            set
            {
                if (_loginStatus == value)
                {
                    return;
                }

                _loginStatus = value;
                OnPropertyChanged(nameof(LoginStatus));
            }
        }

        public bool IsAuthenticated
        {
            get => _isAuthenticated;
            set
            {
                if (_isAuthenticated == value)
                {
                    return;
                }

                _isAuthenticated = value;
                OnPropertyChanged(nameof(IsAuthenticated));
            }
        }

        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set
            {
                if (_selectedTabIndex == value)
                {
                    return;
                }

                _selectedTabIndex = value;
                OnPropertyChanged(nameof(SelectedTabIndex));
            }
        }

        public string? SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText == value)
                {
                    return;
                }

                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                StudentsView.Refresh();
            }
        }

        public string? SelectedMajorFilter
        {
            get => _selectedMajorFilter;
            set
            {
                if (_selectedMajorFilter == value)
                {
                    return;
                }

                _selectedMajorFilter = value;
                OnPropertyChanged(nameof(SelectedMajorFilter));
                StudentsView.Refresh();
            }
        }

        public Student? SelectedStudent
        {
            get => _selectedStudent;
            set
            {
                if (_selectedStudent == value)
                {
                    return;
                }

                _selectedStudent = value;
                OnPropertyChanged(nameof(SelectedStudent));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string? NewName
        {
            get => _newName;
            set
            {
                if (_newName == value)
                {
                    return;
                }

                _newName = value;
                OnPropertyChanged(nameof(NewName));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string? NewEmail
        {
            get => _newEmail;
            set
            {
                if (_newEmail == value)
                {
                    return;
                }

                _newEmail = value;
                OnPropertyChanged(nameof(NewEmail));
            }
        }

        public string? NewMajor
        {
            get => _newMajor;
            set
            {
                if (_newMajor == value)
                {
                    return;
                }

                _newMajor = value;
                OnPropertyChanged(nameof(NewMajor));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string? NewGradeLevel
        {
            get => _newGradeLevel;
            set
            {
                if (_newGradeLevel == value)
                {
                    return;
                }

                _newGradeLevel = value;
                OnPropertyChanged(nameof(NewGradeLevel));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public DateTime? NewDateOfBirth
        {
            get => _newDateOfBirth;
            set
            {
                if (_newDateOfBirth == value)
                {
                    return;
                }

                _newDateOfBirth = value;
                OnPropertyChanged(nameof(NewDateOfBirth));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public DateTime? NewEnrollmentDate
        {
            get => _newEnrollmentDate;
            set
            {
                if (_newEnrollmentDate == value)
                {
                    return;
                }

                _newEnrollmentDate = value;
                OnPropertyChanged(nameof(NewEnrollmentDate));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public int StudentCount => Students.Count;

        public void OnLoaded()
        {
            LastLifecycleEvent = $"Loaded at {DateTime.Now:t}";
            StatusMessage = "Welcome! Use the tabs to explore the student records.";
        }

        public void OnClosing()
        {
            LastLifecycleEvent = $"Closing at {DateTime.Now:t}";
            StatusMessage = "Application is closing.";
        }

        private void Login()
        {
            if (!CanLogin())
            {
                LoginStatus = "Please enter valid credentials.";
                StatusMessage = "Login failed.";
                IsAuthenticated = false;
                return;
            }

            IsAuthenticated = true;
            LoginStatus = $"Welcome, {LoginEmail}";
            StatusMessage = "Welcome!";
            SelectedTabIndex = 1;
        }

        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(LoginEmail)
                && !string.IsNullOrWhiteSpace(LoginPassword)
                && LoginPassword?.Length >= 4;
        }

        private void Logout()
        {
            IsAuthenticated = false;
            LoginStatus = "Please sign in";
            StatusMessage = "Please sign in";
            LoginEmail = string.Empty;
            LoginPassword = string.Empty;
            SelectedTabIndex = 0;
            SelectedStudent = null;
            ResetFilter();
            ClearForm();
        }

        private void AddStudent()
        {
            if (!CanAddStudent())
            {
                return;
            }

            var student = new Student
            {
                Name = NewName!.Trim(),
                Email = NewEmail?.Trim() ?? string.Empty,
                Major = NewMajor ?? string.Empty,
                GradeLevel = NewGradeLevel ?? string.Empty,
                DateOfBirth = NewDateOfBirth ?? DateTime.Today.AddYears(-18),
                EnrollmentDate = NewEnrollmentDate ?? DateTime.Today
            };

            Students.Add(student);
            StatusMessage = $"Added {student.Name}";
            ClearForm();
        }

        private bool CanAddStudent()
        {
            return !string.IsNullOrWhiteSpace(NewName)
                && !string.IsNullOrWhiteSpace(NewMajor)
                && !string.IsNullOrWhiteSpace(NewGradeLevel)
                && NewDateOfBirth.HasValue
                && NewEnrollmentDate.HasValue;
        }

        private void RemoveStudent()
        {
            if (SelectedStudent == null)
            {
                return;
            }

            var name = SelectedStudent.Name;
            Students.Remove(SelectedStudent);
            SelectedStudent = null;
            StatusMessage = $"Removed {name}";
        }

        private void ClearForm()
        {
            NewName = string.Empty;
            NewEmail = string.Empty;
            NewMajor = Majors.FirstOrDefault();
            NewGradeLevel = GradeLevels.FirstOrDefault();
            NewDateOfBirth = DateTime.Today.AddYears(-18);
            NewEnrollmentDate = DateTime.Today;
        }

        private void ResetFilter()
        {
            SearchText = string.Empty;
            SelectedMajorFilter = null;
            StudentsView.Refresh();
            StatusMessage = "Filters cleared.";
        }

        private void OnStudentsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(StudentCount));
            StudentsView.Refresh();
        }

        private bool FilterStudent(object obj)
        {
            if (obj is not Student student)
            {
                return false;
            }

            var matchesSearch = string.IsNullOrWhiteSpace(SearchText)
                || student.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                || student.Email.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                || student.Major.Contains(SearchText, StringComparison.OrdinalIgnoreCase);

            var matchesMajor = string.IsNullOrWhiteSpace(SelectedMajorFilter)
                || student.Major.Equals(SelectedMajorFilter, StringComparison.OrdinalIgnoreCase);

            return matchesSearch && matchesMajor;
        }

        private static ObservableCollection<Student> CreateSeedData()
        {
            return new ObservableCollection<Student>
            {
                new()
                {
                    Name = "Ava Thompson",
                    Email = "ava.thompson@school.edu",
                    Major = "Computer Science",
                    GradeLevel = "Senior",
                    DateOfBirth = new DateTime(2002, 4, 15),
                    EnrollmentDate = new DateTime(2020, 8, 24)
                },
                new()
                {
                    Name = "Liam Carter",
                    Email = "liam.carter@school.edu",
                    Major = "Mathematics",
                    GradeLevel = "Junior",
                    DateOfBirth = new DateTime(2003, 10, 2),
                    EnrollmentDate = new DateTime(2021, 1, 10)
                },
                new()
                {
                    Name = "Sophia Nguyen",
                    Email = "sophia.nguyen@school.edu",
                    Major = "Business Administration",
                    GradeLevel = "Freshman",
                    DateOfBirth = new DateTime(2005, 6, 30),
                    EnrollmentDate = new DateTime(2023, 8, 28)
                },
                new()
                {
                    Name = "Ethan Patel",
                    Email = "ethan.patel@school.edu",
                    Major = "Engineering",
                    GradeLevel = "Sophomore",
                    DateOfBirth = new DateTime(2004, 2, 18),
                    EnrollmentDate = new DateTime(2022, 8, 28)
                },
                new()
                {
                    Name = "Mia Lopez",
                    Email = "mia.lopez@school.edu",
                    Major = "History",
                    GradeLevel = "Senior",
                    DateOfBirth = new DateTime(2002, 12, 5),
                    EnrollmentDate = new DateTime(2020, 8, 24)
                }
            };
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
