import { render, screen } from "@testing-library/react";
import { Provider } from "react-redux";
import { expect, it } from "vitest";
import { store } from "./store";
import { useAppSelector } from "./store/hooks";

function Probe() {
  const loading = useAppSelector((s) => s.ui.loading);
  return <span>{String(loading)}</span>;
}

it("redux store is wired", () => {
  render(
    <Provider store={store}>
      <Probe />
    </Provider>,
  );
  expect(screen.getByText("false")).toBeInTheDocument();
});
