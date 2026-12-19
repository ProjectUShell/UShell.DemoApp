import React from "react";
import ReactDOM from "react-dom";
import {
  Routes,
  Route,
  useLocation,
  useNavigate,
  BrowserRouter,
} from "react-router-dom";
import { Breadcrumb, Layout, Menu } from "antd";
const { Header, Content, Footer } = Layout;

import "antd/dist/antd.css";
import "./index.css";
import "./App.css";

import DemoComponent from "./components/DemoComponent";
import Exercises from "./components/Exercises";
import Workout from "./components/Workout";
import TopMenuLayout from "./components/TopMenuLayout";

const App = () => {
  return (
    <div>Test</div>
    // <BrowserRouter>
    // <TopMenuLayout></TopMenuLayout>
    // </BrowserRouter>
  );
};
ReactDOM.render(<App />, document.getElementById("app"));
