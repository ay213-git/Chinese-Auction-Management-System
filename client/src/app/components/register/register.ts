
// import { UserService } from '../../services/userSrv/user-service';
// import { Component, inject } from '@angular/core';
// import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
// import { CommonModule } from '@angular/common';
// import { UserModel } from '../../models/user-model';

// @Component({
//   selector: 'app-register',
//   standalone: true,
//   imports: [ReactiveFormsModule, CommonModule],
//   templateUrl: './register.html',
//   styleUrls: ['./register.scss'],
// })
// export class Register {
//   userService: UserService = inject(UserService);
//   frmRegister: FormGroup = new FormGroup({
//     // UserName
//     userName: new FormControl('', [
//       Validators.required,
//       Validators.pattern(/^[a-zA-Zא-ת ]+$/), // תוקף לשם בלבד (עברית ולטינית)
//     ]),
//     // Email
//     email: new FormControl('', [
//       Validators.required,
//       Validators.email, // תוקף אימייל תקין
//     ]),
//     // Phone
//     phone: new FormControl('', [
//       Validators.required,
//       Validators.minLength(10),
//       Validators.maxLength(10),
//       Validators.pattern(/^05\d{8}$/), // תוקף טלפון נייד ישראלי
//     ]),
//     // Password
//     password: new FormControl('', [
//       Validators.required,
//       Validators.minLength(6),
//       Validators.pattern(/^\d+$/), // תוקף עבור סיסמה שמכילה רק מספרים
//     ]),
//   });

// //   register() {
// //     const newUser: UserModel = this.frmRegister.value as UserModel;
// //     // this.userService?.register(newUser).subscribe({
// //     //   next: (user) => {
// //     //     console.log('User registered successfully:', user);
// //     //     this.frmRegister.reset();
// //     //   },
// //     //   error: (error) => {
// //     //     console.error('Error registering user:', error);
// //     //   },
// //     // });
// //     this.userService?.register(newUser).subscribe({
// //   next: (user) => {
// //     console.log('User registered successfully:', user);
// //     this.frmRegister.reset();
// //   },
// //   error: (error) => {
// //     console.error('Error registering user:', error);
// //     alert('שגיאה בהרשמה: ' + error.message);
// //   },
// //   complete: () => {
// //     console.log('Registration process completed.');
// //   }
// // });

// //   }
// //   register() {
// //   const newUser: UserModel = this.frmRegister.value as UserModel;
// //   this.userService?.register(newUser).subscribe({
// //     next: (response) => {
// //       console.log('Response from server:', response);  // הדפסת התשובה המתקבלת
// //       if (response && response.success) {
// //         console.log('User registered successfully');
// //         this.frmRegister.reset();
// //       } else {
// //         console.error('Failed to register user:', response.message);
// //       }
// //     },
// //     error: (error) => {
// //       console.error('Error registering user:', error);
// //       alert('שגיאה בהרשמה: ' + error.message);
// //     },
// //     complete: () => {
// //       console.log('Registration process completed.');
// //     }
// //   });
// // }
// register() {
//   const newUser: UserModel = this.frmRegister.value as UserModel;
//   this.userService?.register(newUser).subscribe({
//     next: (response) => {
//       console.log('Response status:', response.status);
//       console.log('Response body:', response.body);
//       if (response.status === 200 && response.body?.success) {
//         console.log('User registered successfully');
//         this.frmRegister.reset();
//       } else {
//         console.error('Failed to register user:', response.body?.message);
//       }
//     },
//     error: (error) => {
//       console.error('Error registering user:', error);
//       alert('שגיאה בהרשמה: ' + error.message);
//     },
//     complete: () => {
//       console.log('Registration process completed.');
//     }
//   });
// }

// }
import { UserService } from '../../services/userSrv/user-service';
import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { UserModel } from '../../models/user-model';
import { Router } from '@angular/router';
import { AlertService } from '../../services/authSrv/AlertService';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './register.html',
  styleUrls: ['./register.scss'],
})
export class Register {
  userService: UserService = inject(UserService);
  router: Router = inject(Router); // <--- הזרקת הראוטר 
  private alertSrv = inject(AlertService);
  frmRegister: FormGroup = new FormGroup({
    // UserName
    userName: new FormControl('', [
      Validators.required,
      Validators.pattern(/^[a-zA-Zא-ת ]+$/), // תוקף לשם בלבד (עברית ולטינית)
    ]),
    // Email
    email: new FormControl('', [
      Validators.required,
      Validators.email, // תוקף אימייל תקין
    ]),
    // Phone
    phone: new FormControl('', [
      Validators.required,
      Validators.minLength(10),
      Validators.maxLength(10),
      Validators.pattern(/^05\d{8}$/), // תוקף טלפון נייד ישראלי
    ]),
    // Password
    password: new FormControl('', [
      Validators.required,
      Validators.minLength(6),
      Validators.pattern(/^\d+$/), // תוקף עבור סיסמה שמכילה רק מספרים
    ]),
  });

  // פונקציית הרישום
  register() {
    const newUser: UserModel = this.frmRegister.value as UserModel;
    
    this.userService?.register(newUser).subscribe({
      next: (response) => {
        console.log('Response from server:', response);  // הדפסת התשובה המתקבלת
        if (response.success) {
          console.log('User registered successfully');
          this.frmRegister.reset();
          this.alertSrv.showAlert("המשתמש נרשם בהצלחה!"); // קריאה לשירות הגלובלי
          this.router.navigate(['/login']); // <--- כאן מתבצע המעבר
        } else {
          console.error('Failed to register user:', response.message);
          this.alertSrv.showAlert("ההרשמה נכשלה: " + response.message); // קריאה לשירות הגלובלי
        }
      },
      error: (error) => {
        console.error('Error registering user:', error);
        this.alertSrv.showAlert("שגיאה בהרשמה: " + error.message); // קריאה לשירות הגלובלי
      },
      complete: () => {
        console.log('Registration process completed.');
      }
    });
  }
}
