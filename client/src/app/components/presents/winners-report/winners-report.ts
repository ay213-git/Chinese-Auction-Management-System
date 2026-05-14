// import { Component } from '@angular/core';

// @Component({
//   selector: 'app-winners-report',
//   imports: [],
//   templateUrl: './winners-report.html',
//   styleUrl: './winners-report.scss',
// })
// export class WinnersReport {

// }
import { Component, inject } from '@angular/core';
import { GiftService } from '../../../services/giftSrv/gift-service';
import { GiftWinnerReport } from '../../../models/giftWinnerReport';
import { Observable } from 'rxjs';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-winners-report',
  imports: [CommonModule],
  templateUrl: './winners-report.html',
  styleUrl: './winners-report.scss',
})
export class WinnersReport {
  winnerReport$!: Observable<GiftWinnerReport[]>;

  private giftsSrv = inject(GiftService);

  ngOnInit(): void {
    this.loadWinnersReport();
  }

  loadWinnersReport(): void {
    this.winnerReport$ = this.giftsSrv.getGiftWinnersReport();
  }
}
