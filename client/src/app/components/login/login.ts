import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/authSrv/auth-service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrls: ['./login.scss'],
})
export class Login {
  authSrv: AuthService = inject(AuthService);
  private router = inject(Router);

  password = '';
  email = '';

  // login(email: string, password: string) {
  //     this.authSrv.login(email, password);
  // }
  login() {
    this.authSrv.login(this.email, this.password).subscribe({
      next: (token) => {
        if (token) {
          console.log('ההתחברות הצליחה');
          // ניווט לאחר התחברות: חזרה ל-gifts
          this.router.navigateByUrl('/gifts');
          // אם יש טוקן, אפשר להנחות את המשתמש לרכיב אחר או לבצע פעולה נוספת
        } else {
          console.log('שגיאה בהתחברות');
        }
      },
      error: (err) => {
        console.error('שגיאה: ', err);
      }
    });
  }
}
// import { CommonModule } from '@angular/common';
// import { Component, inject } from '@angular/core';
// import { FormsModule } from '@angular/forms';
// import { AuthService } from '../../services/authSrv/auth-service';
// import { Router } from '@angular/router';

// @Component({
//   selector: 'app-login',
//   standalone: true,
//   imports: [CommonModule, FormsModule],
//   templateUrl: './login.html',
//   styleUrls: ['./login.scss'],
// })
// export class Login {
//   authSrv: AuthService = inject(AuthService);
//   private router = inject(Router);

//   password = '';
//   email = '';

//   login() {
//   console.log('Attempting login with', this.email, this.password);
//   this.authSrv.login(this.email, this.password).subscribe({
//     next: (token) => {
//       if (token) {
//         console.log('ההתחברות הצליחה');
//         this.router.navigateByUrl('/gifts');
//       } else {
//         console.log('שגיאה בהתחברות');
//       }
//     },
//     error: (err) => {
//       console.error('שגיאה: ', err);
//     }
//   });
// }

// // import { CommonModule } from '@angular/common';
// // import { Component, inject } from '@angular/core';
// // import { FormsModule } from '@angular/forms';
// // import { AuthService } from '../../services/authSrv/auth-service';
// // import { Router } from '@angular/router';

// // @Component({
// //   selector: 'app-login',
// //   standalone: true,
// //   imports: [CommonModule, FormsModule],
// //   templateUrl: './login.html',
// //   styleUrls: ['./login.scss'],
// // })
// // export class Login {

// //   authSrv: AuthService = inject(AuthService)
// //   router = inject(Router);
// //   password = '';
// //   email = '';



// // login() {
// //   this.authSrv.login(this.email, this.password).subscribe((ok) => {
// //     if (ok) {
// //       alert('Login successful!');
// //          this.router.navigate(['/gifts']);
// //     } else {
// //       alert('Login failed. Navigating you to register.');
// //       this.router.navigate(['/register']);
// //     }
// //   });
// // }
  
// // }
