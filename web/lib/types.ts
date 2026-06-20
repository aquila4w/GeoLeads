export interface Location {
  lat: number;
  lng: number;
}

export interface LeadSummary {
  id: number;
  name: string | null;
  leadStatus: string | null;
  location: Location | null;
}

export interface LeadDetail {
  id: number;
  name: string | null;
  address: string | null;
  homeSize: number | null;
  residentSince: number | null;
  bedroomCount: number | null;
  ownerTypeId: number | null;
  ownerType: string | null;
  incomeId: number | null;
  income: string | null;
  homeValueId: number | null;
  homeValue: string | null;
  territoryId: number | null;
  territory: string | null;
  leadStatusId: number | null;
  leadStatus: string | null;
  location: Location | null;
  phoneNumber: string | null;
}

export interface LeadStatus {
  id: number;
  status: string;
}

export interface Participant {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string | null;
}
