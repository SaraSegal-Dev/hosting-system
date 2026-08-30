export interface Review {
    id?: number;              
    rating: number;           
    comment: string;
    createdDate: Date;
    targetUserId: number;     
    reviewerId: number;       
    reviewerName: string;     
}