export interface CatalogDto {
    id: number;
    title: string;
    imgUrl: string;
    description: string ;
    release: string;
    type: number;
    genre: Array<number>;
}