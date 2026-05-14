
// // import { Component, inject } from '@angular/core';
// // import { GiftService } from '../../../services/giftSrv/gift-service';
// // import { GiftModel } from '../../../models/gift-model';
// // import { Router } from '@angular/router';
// // import { CommonModule } from '@angular/common';
// // import { Observable } from 'rxjs';

// // @Component({
// //   selector: 'app-gift-list',
// //   imports: [CommonModule],
// //   templateUrl: './gift-list.html',
// //   styleUrls: ['./gift-list.scss']
// // })
// // export class GiftList {
// //   gifts$!: Observable<GiftModel[]>; // Observable of gifts

// //   private giftSrv = inject(GiftService);
// //   private router = inject(Router);

// //   ngOnInit(): void {
// //     this.loadGifts(); // Load the gifts when the component initializes
// //   }

// //   loadGifts(): void {
// //     this.gifts$ = this.giftSrv.getAll(); // Get all gifts from the server
// //   }

// //   goToGiftDetails(giftId: number): void {
// //     if (giftId > 0) {  // ודא ש-giftId תקין לפני הניווט
// //       this.router.navigate([`/gift-details/${giftId}`]); // Navigate to the gift details page
// //     } else {
// //       console.error('Invalid Gift ID');
// //     }
// //   }

// //   trackById(index: number, gift: GiftModel) {
// //     return gift.id;
// //   }
// // }
// import { Component, inject } from '@angular/core';
// import { GiftService } from '../../../services/giftSrv/gift-service';
// import { GiftModel } from '../../../models/gift-model';
// import { Router } from '@angular/router';
// import { CommonModule } from '@angular/common';
// import { Observable } from 'rxjs';

// @Component({
//   selector: 'app-gift-list',
//   imports: [CommonModule],
//   templateUrl: './gift-list.html',
//   styleUrls: ['./gift-list.scss']
// })
// export class GiftList {
//   gifts$!: Observable<GiftModel[]>; // Observable of gifts

//   private giftSrv = inject(GiftService);
//   private router = inject(Router);

//   ngOnInit(): void {
//     this.loadGifts(); // Load the gifts when the component initializes
//   }

//   loadGifts(): void {
//     this.gifts$ = this.giftSrv.getAll(); // Get all gifts from the server
//   }

//   goToGiftDetails(giftId: number): void {
//     if (giftId > 0) {  // ודא ש-giftId תקין לפני הניווט
//       this.router.navigate([`/gift-details/${giftId}`]); // Navigate to the gift details page
//     } else {
//       console.error('Invalid Gift ID');
//     }
//   }

//   trackById(index: number, gift: GiftModel) {
//     return gift.id;
//   }
// }
import { Component, inject } from '@angular/core';
import { GiftService } from '../../../services/giftSrv/gift-service';
import { GiftModel } from '../../../models/gift-model';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Observable } from 'rxjs';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-gift-list',
  imports: [CommonModule, FormsModule],
  templateUrl: './gift-list.html',
  styleUrls: ['./gift-list.scss']
})
export class GiftList {
  gifts$!: Observable<GiftModel[]>;
  categories: string[] = [];
  selectedCategory: string = '';

  private giftSrv = inject(GiftService);
  private router = inject(Router);

  ngOnInit(): void {
    this.loadCategories();
    this.loadGifts();
  }

  loadCategories(): void {
    this.giftSrv.getAllCategories().subscribe({
      next: cats => this.categories = cats,
      error: err => console.error('Error loading categories', err)
    });
  }

  loadGifts(): void {
    if (this.selectedCategory) {
      this.gifts$ = this.giftSrv.filterByCategory(this.selectedCategory);
    } else {
      this.gifts$ = this.giftSrv.getAll();
    }
  }

  onCategoryChange(): void {
    this.loadGifts();
  }

  goToGiftDetails(giftId: number): void {
    if (giftId > 0) this.router.navigate([`/gift-details/${giftId}`]);
  }

  trackById(index: number, gift: GiftModel) {
    return gift.id;
  }
}
