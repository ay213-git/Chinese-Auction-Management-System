import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PresentList } from './present-list';

describe('PresentList', () => {
  let component: PresentList;
  let fixture: ComponentFixture<PresentList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PresentList]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PresentList);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
