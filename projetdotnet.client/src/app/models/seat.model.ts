export type SeatStatus = 'Libre' | 'Temporaire' | 'Paye' | 0 | 1 | 2;

export interface Seat {
  id: number;
  row: number;
  number: number;
  status: SeatStatus;
  zone: string;
  price: number;
}
