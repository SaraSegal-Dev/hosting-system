import { Routes } from '@angular/router';
import { ListingList } from '../components/listing_comp/listing-list/listing-list';
import { ListingDetail } from '../components/listing_comp/listing-detail/listing-detail';
import { CreateListing } from '../components/listing_comp/create-listing/create-listing';
import { SignIn } from '../components/user_comp/sign-in/sign-in';
import { SignUp } from '../components/user_comp/sign-up/sign-up';
import { AddReview } from '../components/review_comp/add-review/add-review';
import { PersonalArea } from '../components/personal-area/personal-area';
import { CreateBooking } from '../components/booking_comp/create-booking/create-booking';

export const routes: Routes = [
    { path: 'listingList', component: ListingList },
    { path: 'listingDetail/:id', component: ListingDetail },
    { path: 'createListing', component: CreateListing },
    { path: 'signIn', component: SignIn },
    { path: 'signUp/:email/:password', component: SignUp },
    { path: 'addreview', component: AddReview },
    { path: 'personalArea', component: PersonalArea },
    { path: 'createBooking/:listingId/:initiatorId/:listing', component:CreateBooking}
];
