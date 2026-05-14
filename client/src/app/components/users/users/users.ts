
// // // import { Component, OnInit } from '@angular/core';
// // // import { UserModel } from '../../../models/user-model';
// // // import { UserService } from '../../../services/userSrv/user-service';
// // // import { ChangeDetectorRef } from '@angular/core';
// // // import { CommonModule } from '@angular/common';

// // // type NewType = UserModel;

// // //  @Component({
// // //       selector: 'app-users',
// // //       imports: [CommonModule],
// // //       templateUrl: './users.html',
// // //       styleUrl: './users.scss',
// // //     })
// // // export class Users implements OnInit {
// // //   users: NewType[] = [];
// // //   isLoading: boolean = false;
// // //   errorMessage: string = '';

// // //   constructor(private userService: UserService, private cd: ChangeDetectorRef) {}

// // //   ngOnInit(): void {
// // //     this.getAllUsers();
// // //   }

// // //   // פונקציה להורדת כל המשתמשים
// // //   getAllUsers(): void {
// // //     this.isLoading = true;
// // //     this.userService.getAllUsers().subscribe({
// // //       next: (response) => {
// // //         this.users = response;
// // //         console.log('Users list after update:', this.users); // לוג כאן
// // //         this.isLoading = false;
// // //       },
// // //       error: (error) => {
// // //         this.errorMessage = 'Failed to load users.';
// // //         this.isLoading = false;
// // //       }
// // //     });
// // //   }

// // //   // פונקציה למחיקת משתמש
// // //   deleteUser(id: number | undefined): void {
// // //     if (id === undefined) {
// // //       this.errorMessage = "User ID is undefined!";
// // //       return;
// // //     }

// // //     console.log('Deleting user with ID:', id); // לוודא שה-ID נכון

// // //     // מאשר מחיקה עם הודעת אישור
// // //     if (confirm("Are you sure you want to delete this user?")) {
// // //       this.userService.deleteUser(id).subscribe({
// // //         next: (response) => {
// // //           // עדכון הרשימה אחרי המחיקה
// // //           this.users = this.users.filter(user => user.id !== id);
// // //           this.cd.detectChanges(); // עדכון ה-UI בצורה מיידית
// // //           console.log('Updated users list:', this.users); // בדוק שהרשימה התעדכנה
// // //         },
// // //         error: (error) => {
// // //           this.errorMessage = 'Failed to delete user.';
// // //         }
// // //       });
// // //     }
// // //   }
// // // }
// // import { Component, OnInit } from '@angular/core';
// // import { UserModel } from '../../../models/user-model';
// // import { UserService } from '../../../services/userSrv/user-service';
// // import { ChangeDetectorRef } from '@angular/core';
// // import { CommonModule } from '@angular/common';

// // type NewType = UserModel;

// // @Component({
// //   selector: 'app-users',
// //   imports: [CommonModule],
// //   templateUrl: './users.html',
// //   styleUrls: ['./users.scss'],
// // })
// // export class Users implements OnInit {
// //   users: NewType[] = [];
// //   isLoading: boolean = false;
// //   errorMessage: string = '';

// //   constructor(private userService: UserService, private cd: ChangeDetectorRef) {}

// //   ngOnInit(): void {
// //     this.getAllUsers();
// //   }

// //   // פונקציה להורדת כל המשתמשים
// //   getAllUsers(): void {
// //     this.isLoading = true;
// //     this.userService.getAllUsers().subscribe({
// //       next: (response) => {
// //         this.users = response;
// //         this.isLoading = false;
// //       },
// //       error: (error) => {
// //         this.errorMessage = 'Failed to load users.';
// //         this.isLoading = false;
// //       }
// //     });
// //   }

// //   // פונקציה למחיקת משתמש
// //   deleteUser(id: number | undefined): void {
// //     if (id === undefined) {
// //       this.errorMessage = "User ID is undefined!";
// //       return;
// //     }

// //     console.log('Deleting user with ID:', id); // לוודא שה-ID נכון

// //     // מאשר מחיקה עם הודעת אישור
// //     if (confirm("Are you sure you want to delete this user?")) {
// //       this.userService.deleteUser(id).subscribe({
// //         next: (response) => {
// //           // קריאה מחדש ל-getAllUsers כדי לרענן את הרשימה מה-API
// //           this.getAllUsers();
// //         },
// //         error: (error) => {
// //           this.errorMessage = 'Failed to delete user.';
// //         }
// //       });
// //     }
// //   }
// // }
// import { Component, OnInit } from '@angular/core';
// import { UserModel } from '../../../models/user-model';
// import { UserService } from '../../../services/userSrv/user-service';
// import { ChangeDetectorRef } from '@angular/core';
// import { CommonModule } from '@angular/common';

// type NewType = UserModel;

// @Component({
//   selector: 'app-users',
//   imports: [CommonModule],
//   templateUrl: './users.html',
//   styleUrls: ['./users.scss'],
// })
// export class Users implements OnInit {
//   users: NewType[] = [];
//   isLoading: boolean = false;
//   errorMessage: string = '';

//   constructor(private userService: UserService, private cd: ChangeDetectorRef) {}

//   ngOnInit(): void {
//     this.getAllUsers();
//   }

//   // פונקציה להורדת כל המשתמשים
//   getAllUsers(): void {
//     this.isLoading = true;
//     this.userService.getAllUsers().subscribe({
//       next: (response) => {
//         this.users = response;
//         this.isLoading = false;
//       },
//       error: (error) => {
//         this.errorMessage = 'Failed to load users.';
//         this.isLoading = false;
//       }
//     });
//   }

//   // פונקציה למחיקת משתמש
//   deleteUser(id: number | undefined): void {
//     if (id === undefined) {
//       this.errorMessage = "User ID is undefined!";
//       return;
//     }

//     console.log('Deleting user with ID:', id); // לוודא שה-ID נכון

//     // מאשר מחיקה עם הודעת אישור
//     if (confirm("Are you sure you want to delete this user?")) {
//       this.userService.deleteUser(id).subscribe({
//         next: (response) => {
//           // קריאה מחדש ל-getAllUsers כדי לרענן את הרשימה מה-API
//           this.getAllUsers();
//         },
//         error: (error) => {
//           this.errorMessage = 'Failed to delete user.';
//         }
//       });
//     }
//   }

//   // פונקציה לטיפול ב-trackBy, להבטיח שה-DOM יתעדכן בצורה יעילה יותר
//   trackById(index: number, user: UserModel): number {
//   return user.id ?? -1;  // אם user.id הוא undefined, נחזיר -1 (או ערך ברירת מחדל אחר)
// }
// }
import { Component, OnInit } from '@angular/core';
import { UserModel } from '../../../models/user-model';
import { UserService } from '../../../services/userSrv/user-service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-users',
  imports: [CommonModule],
  templateUrl: './users.html',
  styleUrls: ['./users.scss'],
})
export class Users implements OnInit {
  users: UserModel[] = [];
  isLoading: boolean = false;
  errorMessage: string = '';
  selectedId: number = -1; // -1 = לא נבחר משתמש

  constructor(private userService: UserService) {}

  ngOnInit(): void {
    this.getAllUsers();
  }

  // פונקציה להורדת כל המשתמשים
  getAllUsers(): void {
    this.isLoading = true;
    this.userService.getAllUsers().subscribe({
      next: (response) => {
        this.users = response;
        this.isLoading = false;
      },
      error: (error) => {
        this.errorMessage = 'Failed to load users.';
        this.isLoading = false;
      }
    });
  }

  // פונקציה למחיקת משתמש
  deleteUser(id: number | undefined): void {
    if (id === undefined) {
      this.errorMessage = "User ID is undefined!";
      return;
    }

    if (confirm("Are you sure you want to delete this user?")) {
      this.userService.deleteUser(id).subscribe({
        next: () => {
          // קריאה מחדש ל-getAllUsers כדי לרענן את הרשימה מה-API
          this.getAllUsers();
        },
        error: (error) => {
          this.errorMessage = 'Failed to delete user.';
        }
      });
    }
  }

  // פונקציה לטיפול ב-trackBy, להבטיח שה-DOM יתעדכן בצורה יעילה יותר
  trackById(index: number, user: UserModel): number {
    return user.id ?? -1;  // אם user.id הוא undefined, נחזיר -1
  }

  // פונקציה להוספת משתמש (או יצירת משתמש חדש)
  addUser(): void {
    this.selectedId = 0;  // מצב שבו לא נבחר ID
    // הוצאת רכיב חדש של עריכה
  }

  saveUser(user: UserModel): void {
   
      // עדכון
      this.userService.updateUser(this.selectedId, user).subscribe({
        next: () => this.getAllUsers(),
        error: (err) => console.error('Error updating user:', err)
      });
    }
  }
