export type OccupationalHealthTab =
  | 'exams'
  | 'drugs'
  | 'disabilities'
  | 'fatigue'
  | 'prescriptions';

export interface OccupationalHealthViewProps {
  companyId?: number;
}
