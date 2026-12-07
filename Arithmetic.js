function arithmetic(operation, left, right) {
  for (const [name, value] of [["left", left], ["right", right]]) {
    if (value === null || value === undefined) {
      return { ok: false, error: `${name} input cannot be null or undefined.` };
    }
    if (typeof value !== "number" || !Number.isFinite(value)) {
      return { ok: false, error: `${name} input must be a finite number.` };
    }
    if (value < 0) {
      return { ok: false, error: `${name} input cannot be negative.` };
    }
  }

  switch (operation) {
    case "add":
      return { ok: true, value: left + right };
    case "subtract":
      return { ok: true, value: left - right };
    case "multiply":
      return { ok: true, value: left * right };
    case "divide":
      if (right === 0) {
        return { ok: false, error: "Division by zero is not allowed." };
      }
      return { ok: true, value: left / right };
    default:
      return { ok: false, error: "Unknown arithmetic operation." };
  }
}

module.exports = arithmetic;
