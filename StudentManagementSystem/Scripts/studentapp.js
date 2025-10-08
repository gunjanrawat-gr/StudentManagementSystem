


var app = angular.module("studentapp", []);

app.controller("studentCtrl", function ($scope, $http) {

    console.log("Controller loaded", $scope);

    $scope.students = [];
    $scope.departments = [];
    $scope.courses = [];
    $scope.classes = [];
    $scope.student = {};







    $scope.loadDropdowns = function () {
        $http.get("/Student/GetDepartments").then(function (res) {
            $scope.departments = res.data || [];
        });
        $http.get("/Student/GetCourses").then(function (res) {
            $scope.courses = res.data || [];
        });
        $http.get("/Student/GetClasses").then(function (res) {
            $scope.classes = res.data || [];
        });
    };
    $scope.getStudents = function () {
        $http.get("/Student/GetAll")
            .then(function (response) {
                $scope.students = (response.data || []).map(function (s) {
                    // normalize IDs to numbers or empty string for selects
                    s.DeptId = s.DeptId ? parseInt(s.DeptId) : '';
                    s.CourseId = s.CourseId ? parseInt(s.CourseId) : '';
                    s.ClassId = s.ClassId ? parseInt(s.ClassId) : '';

                    // convert DOB to JS Date so <input type="date" ng-model="student.DOB"> shows value

                    return s;
                });
                //$scope.getStudents = function () {
                //    $http.get("/Student/GetAll")
                //        .then(function (response) {
                //            $scope.students = response.data;
                //        }, function (error) {
            }, function (error) {
                alert("Error loading students!");
            });
    };
    $scope.loadDropdowns();
    $scope.getStudents();
   


    $scope.saveStudent = function () {
        if (!$scope.student.FirstName || !$scope.student.LastName || !$scope.student.Email || !$scope.student.Photo) {
            return alert("Please fill first name, last name, email and upload a photo.");
        }
        if ($scope.student.Rollno) {
            // Existing student → call Update
            $http.post("/Student/Update", $scope.student)
                .then(function (res) {
                    alert("Updated successfully");
                    $scope.getStudents();
                    $scope.clearForm();
                });
        } else {

            $http.post("/Student/Create", $scope.student)
                .then(function (res) {
                    alert("Saved");
                    $scope.getStudents();
                    $scope.clearForm();          // clear the form after save


                }
                );
        }
    };

    $scope.clearForm = function () {
        $scope.student = {};
        $scope.photoPreview = null;

        // Clear file input element
        var fileInput = document.getElementById("Photo");
        if (fileInput) fileInput.value = "";
    };



    $scope.editStudent = function (s) {
        $scope.student = angular.copy(s);

        if (s.DOB) {
            var d = new Date(s.DOB);
            var month = (d.getMonth() + 1).toString().padStart(2, '0');
            var day = d.getDate().toString().padStart(2, '0');
            var year = d.getFullYear();
            $scope.student.DOB = `${year}-${month}-${day}`;
        }
        $scope.student.DeptId = parseInt(s.DeptId) || '';
        $scope.student.CourseId = parseInt(s.CourseId) || '';
        $scope.student.ClassId = parseInt(s.ClassId) || '';
        $scope.photoPreview = s.Photo;

    };

    $scope.deleteStudent = function (rollno) {
        if (confirm("Are you sure you want to delete this student?")) {
            $http.post("/Student/Delete?rollno=" + rollno)
                .then(function (response) {
                    alert("Student deleted");
                    $scope.getStudents();
                }, function (error) {
                    alert("Error deleting student!");
                });
        }
    };
    $scope.uploadPhoto = function () {
        var fileInput = document.getElementById("Photo");
        if (!fileInput.files[0]) {
            return alert("Select photo first");
        }
        var fd = new FormData();
        fd.append("file", fileInput.files[0]);

        $http.post("/Student/UploadPhoto", fd, {
            transformRequest: angular.identity,
            headers: { "Content-Type": undefined }
        }).then(function (res) {
            if (res.data.success) {
                $scope.student.Photo = res.data.path;
                alert("Uploaded");
            }
        });
    };


});
        

