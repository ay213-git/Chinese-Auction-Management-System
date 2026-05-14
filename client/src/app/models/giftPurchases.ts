import { PurchaseModel } from "./purchase-model";

export class GiftPurchases{
  giftId!: number;         // מזהה המתנה
  giftName!: string;       // שם המתנה
  purchases: PurchaseModel[] = [];  // רשימה של רכישות הקשורות למתנה
}