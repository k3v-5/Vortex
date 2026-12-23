import React from 'react';
import { getActiveCompanyId } from '../api/client';
import { TripTrackingView } from './TripTrackingView';

export interface TrafficControlAndTripTrackingViewProps {
  companyId?: number;
}

export const TrafficControlAndTripTrackingView: React.FC<TrafficControlAndTripTrackingViewProps> = ({
  companyId = getActiveCompanyId(),
}) => <TripTrackingView companyId={companyId} initialWorkspace="traffic" />;

export default TrafficControlAndTripTrackingView;
