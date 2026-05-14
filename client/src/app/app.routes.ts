// // import { Routes } from '@angular/router';

// // export const routes: Routes = [];
// // import { NgModule } from '@angular/core';
// // import { RouterModule, Routes } from '@angular/router';
// // import { Login } from './components/login/login';
// // import { Gifts } from './components/presents/gifts/present-list';
// // import { DonorList } from './components/donors/donor-list/donor-list';

// // export const routes: Routes = [
// //   { path: '', component: Login },  // דף התחברות כברירת מחדל
// //   { path: 'gifts', component: Gifts },
// //   { path: 'donors', component: DonorList },
// //  // { path: '**', redirectTo: '' },  // במקרה של כתובת שגויה, חזרה לדף ההתחברות
// // ];

// // @NgModule({
// //   imports: [RouterModule.forRoot(routes)],
// //   exports: [RouterModule]
// // })
// // export class AppRoutingModule {}
// import { Routes } from '@angular/router';
// import { Login } from './components/login/login';
// import { Register } from './components/register/register';
// import { Gifts } from './components/presents/gifts/present-list';
// import { DonorList } from './components/donors/donor-list/donor-list';
// import { PurchaseList } from './components/purchases/purchase-list/purchase-list';
// import { AuthGuard } from './services/authSrv/auth.guard';

// export const routes: Routes = [
// //   { path: '', component: Login },
// //   { path: 'register', component: Register },
// //   { path: 'gifts', component: Gifts, canActivate: [AuthGuard] },
// //   { path: 'donors', component: DonorList, canActivate: [AuthGuard] },
// //   { path: 'purchases', component: PurchaseList, canActivate: [AuthGuard] },
// //   { path: '**', redirectTo: '' }
// ];
import { Routes } from '@angular/router';
import { Login } from './components/login/login';
import { Register } from './components/register/register';
import { Gifts } from './components/presents/gifts/present-list';
import { DonorList } from './components/donors/donor-list/donor-list';
import { PurchaseList } from './components/purchases/purchase-list/purchase-list';
import { AuthGuard } from './services/authSrv/auth.guard';
import { AdminPurchase } from './components/purchases/admin-purchase/admin-purchase';
import { Gift } from './components/gifts/gift/gift';
import { GiftList } from './components/gifts/gift-list/gift-list';
import { Users } from './components/users/users/users';
import { WinnersReport } from './components/presents/winners-report/winners-report';



export const routes: Routes = [

  { path: '', redirectTo: 'gifts', pathMatch: 'full' },

  { path: 'gifts', component: GiftList },
  { path: 'gifts/manage', component: Gifts, canActivate: [AuthGuard], data: { role: 'manager' } },

  { path: 'donors', component: DonorList, canActivate: [AuthGuard], data: { role: 'manager' } },

  { path: 'purchases', component: PurchaseList, canActivate: [AuthGuard], data: { role: 'user' } },
  { path: 'purchases/manage', component: AdminPurchase, canActivate: [AuthGuard], data: { role: 'manager' } },

  { path: 'gift-details/:id', component: Gift },

  { path: 'users', component: Users, canActivate: [AuthGuard], data: { role: 'manager' } },

  { path: 'winners-report', component: WinnersReport, canActivate: [AuthGuard], data: { role: 'manager' } },

  { path: 'login', component: Login },
  { path: 'register', component: Register },

  { path: '**', redirectTo: 'gifts' }
];

  // { path: '', redirectTo: 'gifts', pathMatch: 'full' }, // דף הבית: מתנות
  // { path: 'gifts', component: GiftList },
  // { path: 'gifts/manage', component: Gifts},
  // { path: 'donors', component: DonorList},
  // { path: 'purchases', component: PurchaseList},
  // { path: 'purchases/manage', component: AdminPurchaseList},
  // { path: 'gift-details/:id', component: Gift },
  // { path: 'users', component: Users },
  // { path: 'winners-report', component: WinnersReport },
 
 
  // { path: 'login', component: Login },
  // { path: 'register', component: Register },
  // { path: '**', redirectTo: 'gifts' } // כל כתובת לא נכונה חוזרת לדף הבית
// ];






 //{ path: 'update/:id', component: UpdateUserComponent },
//   { path: 'gifts/manage', component: Gifts, canActivate: [AuthGuard], data: { role: 'manager' } },
//   { path: 'donors', component: DonorList, canActivate: [AuthGuard], data: { role: 'manager' } },
//   { path: 'purchases', component: PurchaseList, canActivate: [AuthGuard], data: { role: 'user' } },
