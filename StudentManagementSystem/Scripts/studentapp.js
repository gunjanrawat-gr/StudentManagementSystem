var app = angular.module("studentapp", ["ngRoute"]);
toastr.options.timeOut = 2000;

app.config(function ($routeProvider) {
    $routeProvider
        .when("/students", {
            templateUrl: "/Content/Templates/students.html",
            controller: "studentCtrl"
        })
        .when("/add", {
            templateUrl: "/Content/Templates/student-form.html",
            controller: "studentFormCtrl"
        })
        .when("/edit/:rollno", {
            templateUrl: "/Content/Templates/student-form.html",
            controller: "studentFormCtrl"
        })
        .otherwise({ redirectTo: "/students" });
});

app.service("StudentService", function ($http) {
    this.getAll = function () { return $http.get("/Student/GetAll"); };
    this.getDepartments = function () { return $http.get("/Student/GetDepartments"); };
    this.getClasses = function () { return $http.get("/Student/GetClasses"); };
    this.getCoursesByDepartment = function (deptId) {
        return $http.get("/Student/GetCoursesByDept?deptId=" + deptId);
    };
    this.create = function (s) { return $http.post("/Student/Create", s); };
    this.update = function (s) { return $http.post("/Student/Update", s); };
    this.delete = function (id) { return $http.post("/Student/Delete?rollno=" + id); };
});

app.controller("navCtrl", function ($scope, $location) {
    $scope.location = $location;
});


app.controller("studentCtrl", function ($scope, StudentService, $location) {
    $scope.students = [];
    $scope.departments = [];
    $scope.sortColumn = "Rollno";
    $scope.reverseSort = false;

    StudentService.getAll().then(r => { $scope.students = r.data; });
    StudentService.getDepartments().then(r => { $scope.departments = r.data; });

    $scope.loadClasses = function () {
        StudentService.getClasses().then(function (r) {
            $scope.classes = r.data;
        });
    };


    $scope.sortData = function (col) {
        $scope.reverseSort = ($scope.sortColumn == col) ? !$scope.reverseSort : false;
        $scope.sortColumn = col;
    };

    $scope.clientFilter = function (s) {
        if ($scope.searchText && !(`${s.FirstName} ${s.LastName}`.toLowerCase().includes($scope.searchText.toLowerCase())))
            return false;
        if ($scope.selectedDept && s.DeptName != $scope.selectedDept)
            return false;
        return true;
    };

    $scope.showDeletePopup = function (id) {
        $scope.toDelete = id;
        var modal = new bootstrap.Modal(document.getElementById('deleteModal'));
        modal.show();
    };

    $scope.showEditModal = function (student) {
        $scope.editStudent = angular.copy(student);

        if ($scope.editStudent.DOB) {
            $scope.editStudent.DOB = new Date($scope.editStudent.DOB);
        }
        $scope.loadClasses();
        $scope.loadCourses($scope.editStudent.DeptId); // load courses for selected dept
        var modal = new bootstrap.Modal(document.getElementById('editStudentModal'));
        modal.show();
    };

    $scope.saveEditStudent = function () {
        if (!$scope.editStudent.ClassId) {
            window.toastr.error("Please select a valid Class!");
            return;
        }
        StudentService.update($scope.editStudent).then(() => {
            window.toastr.success("Student updated successfully!");
            StudentService.getAll().then(r => { $scope.students = r.data; });
            bootstrap.Modal.getInstance(document.getElementById('editStudentModal')).hide();
        }).catch(() => {
            window.toastr.error("Error updating student!");
        });
    };

    $scope.uploadEditPhoto = function (file) {
        if (!file) return;

        var formData = new FormData();
        formData.append("file", file);

        $http.post("/Student/UploadPhoto", formData, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        }).then(function (r) {
            if (r.data.success) {
                $scope.editStudent.Photo = r.data.path;
                window.toastr.success("Photo uploaded!");
            } else {
                window.toastr.error("Photo upload failed!");
            }
        }).catch(function () {
            window.toastr.error("Photo upload failed!");
        });
    };
    $scope.loadCourses = function (deptId) {
        if (!deptId) {
            $scope.courses = [];
            return;
        }
        StudentService.getCoursesByDepartment(deptId).then(r => {
            $scope.courses = r.data;
        });
    };


    $scope.showDeletePopup = function (id) {
        $scope.toDelete = id;
        var modal = new bootstrap.Modal(document.getElementById('deleteModal'));
        modal.show();
    };

    $scope.confirmDelete = function () {
        StudentService.delete($scope.toDelete).then(() => {
            window.toastr.success("Student deleted successfully!");
            StudentService.getAll().then(r => { $scope.students = r.data; });
            bootstrap.Modal.getInstance(document.getElementById('deleteModal')).hide();
        }).catch(() => {
            window.toastr.error("Error deleting student!");
        });
    };
});


app.controller("studentFormCtrl", function ($scope, StudentService, $routeParams, $location, $http, $timeout) {
    $scope.student = {};
    $scope.formTitle = $routeParams.rollno ? "Edit Student" : "Add Student";
    $scope.departments = [];
    $scope.courses = [];
    $scope.classes = [];

    StudentService.getDepartments().then(r => { $scope.departments = r.data; });
    StudentService.getClasses().then(r => { $scope.classes = r.data; });

    if ($routeParams.rollno) {
        StudentService.getAll().then(r => {
            $scope.student = r.data.find(x => x.Rollno == $routeParams.rollno);
            if ($scope.student.DeptId) {
                $scope.loadCourses($scope.student.DeptId); // Load courses for selected department
            }
        });
    }

    $scope.loadCourses = function (deptId) {
        if (!deptId) { $scope.courses = []; return; }
        StudentService.getCoursesByDepartment(deptId).then(r => {
            $scope.courses = r.data;
        });
    };



    $scope.uploadPhoto = function (file) {
        if (!file) return;

        var formData = new FormData();
        formData.append("file", file);

        $http.post("/Student/UploadPhoto", formData, {
            transformRequest: angular.identity,
            headers: { 'Content-Type': undefined }
        }).then(function (r) {

                if (r.data.success) {
                    $scope.student.Photo = r.data.path;
                    $timeout(function () {

                        window.toastr.success("Photo uploaded!");
                    });
                } else {
                    $timeout(function () {

                        window.toastr.error("Photo upload failed!");
                    });
            }
            
    }).catch(function () {
        $timeout(function () {
          window.toastr.error("Photo upload failed!");
        });
    });
};
    $scope.saveStudent = function () {
        if (!$scope.student.ClassId) {
            window.toastr.error("Please select a valid Class!");
            return;
        }
        if ($scope.student.Rollno) {
            // Update existing student
            StudentService.update($scope.student).then(()=>{
                window.toastr.success("Student updated successfully!");
                $location.path("/students"); // redirect
            });
        } else {
            // Add new student
            StudentService.create($scope.student).then((response) => {
                if (response.data.success) {
                    window.toastr.success("Student added successfully! Rollno: " + response.data.rollno);
                    // If you want to push into local list (optional)
                    // $scope.students.push($scope.student);
                    $scope.student = {}; // reset form
                    $scope.courses = []; // reset courses dropdown
                    $location.path("/students"); // redirect to student list
                }
            }).catch(() => {

                window.toastr.error("Error adding student!");
            });
        }
    };

});