// Import the functions you need from the SDKs you need
import { initializeApp } from "firebase/app";
import { getAnalytics } from "firebase/analytics";
import { getStorage } from "firebase/storage";
// TODO: Add SDKs for Firebase products that you want to use
// https://firebase.google.com/docs/web/setup#available-libraries

// Your web app's Firebase configuration
// For Firebase JS SDK v7.20.0 and later, measurementId is optional
const firebaseConfig = {
  apiKey: "AIzaSyDu8e3d0JzG3BnacQUme3Mmjf2BtBL4D40",
  authDomain: "fileupload-674e6.firebaseapp.com",
  databaseURL: "https://fileupload-674e6-default-rtdb.firebaseio.com",
  projectId: "fileupload-674e6",
  storageBucket: "fileupload-674e6.appspot.com",
  messagingSenderId: "4314351471",
  appId: "1:4314351471:web:fa330f7560db75fbd2ca9a",
  measurementId: "G-S70T9W16LL"
};

// Initialize Firebase
const app = initializeApp(firebaseConfig);
export const fileUpload = getStorage(app);