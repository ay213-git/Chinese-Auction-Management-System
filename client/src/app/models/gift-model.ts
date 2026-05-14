
export class GiftModel {
    id ?: number ;
    name!: string;
    description?:string;
    category?:number;
    donorId !: number ;// רק מזהה התורם, לא את כל האובייקט
    price : number = 10;
    imagePath?: string;
}

        

