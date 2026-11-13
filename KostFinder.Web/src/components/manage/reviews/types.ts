export interface KostReview {
  id: string;
  kostId: string;
  kostName: string;
  kostOwnerId?: string;
  userId: string;
  userName: string;
  userEmail: string;
  rating: number; // 1 - 5
  cleanlinessRating: number; // 1 - 5
  safetyRating: number; // 1 - 5
  comment: string;
  images?: string[];
  createdAt: string;
}
