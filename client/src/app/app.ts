
import { Component, signal, inject } from '@angular/core';
import { RouterOutlet, RouterLink, Router } from '@angular/router';
import { AuthService } from './services/authSrv/auth-service';
import { CommonModule } from '@angular/common';
import { AlertService } from './services/authSrv/AlertService';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink],
  templateUrl: './app.html',
  styleUrls: ['./app.scss']
})
export class App {
  protected readonly title = signal('project');

  public alertSrv = inject(AlertService);
  private auth = inject(AuthService);
  private router = inject(Router);

  isLoggedIn() {
    return this.auth.isLoggedIn();
  }
  isUser() {
    return this.auth.isUser();
  }


  isManager() {
    return this.auth.isManager();
  }

  logout() {
    this.auth.logout();
    this.router.navigateByUrl('/gifts'); // אחרי התנתקות חוזרים לדף הבית
  }
}
